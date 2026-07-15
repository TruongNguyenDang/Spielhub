```dbml
Project SpielHub {
  database_type: "PostgreSQL"
  Note: "SpielHub – Backend Learning Project\nERD v2.0\nPK: bigint (auto-increment)\nTimestamp: timestamptz (UTC)\nORM: Entity Framework Core + Npgsql"
}

// ╔══════════════════════════════════════════╗
// ║                 ENUMS                    ║
// ╚══════════════════════════════════════════╝

Enum user_status {
  active
  inactive
  banned
}

Enum follow_status {
  following  // Twitter-style: follow tức thì, không cần duyệt. Bạn bè = cả 2 cùng follow nhau (application layer)
  blocked    // Người bị block không thể xem profile hoặc follow lại
}

Enum presence_status {
  online
  offline
  in_match
  away
}

Enum match_status {
  draft
  scheduled
  in_progress
  completed
  cancelled
}

Enum match_mode {
  solo        // 1 người chơi, không đối thủ (speed-run, solo challenge...)
  one_vs_one  // 2 người đối kháng trực tiếp
  team        // 2+ team đối kháng
}

Enum tournament_status {
  draft
  registration_open
  ongoing
  completed
  cancelled
}

Enum tournament_format {
  single_elimination  // Thua là bị loại
  double_elimination  // Cần thua 2 lần mới bị loại
  round_robin         // Đấu vòng tròn, tính tổng điểm
  swiss               // Đấu cặp theo điểm, không bị loại
}

Enum registration_status {
  pending    // Chờ Publisher duyệt
  approved   // Đã duyệt
  rejected   // Bị từ chối
  withdrawn  // Team tự rút trước khi được duyệt
}

Enum notification_status {
  unread
  read
  archived
}

Enum leaderboard_scope {
  global      // Toàn hệ thống
  game        // Theo Game
  tournament  // Theo Tournament
  season      // Theo mùa (tương lai)
}

// ╔══════════════════════════════════════════╗
// ║               IDENTITY                   ║
// ╚══════════════════════════════════════════╝

Table roles {
  id          bigint       [pk, increment]
  name        varchar(50)  [not null, unique, note: 'Giá trị cố định: Guest | Player | Publisher | Administrator']
  description varchar(255)
  created_at  timestamptz  [not null]
  updated_at  timestamptz

  Note: 'Bảng cố định, số lượng nhỏ, không cần soft delete.\n\nPublisher = Studio sở hữu game, tương tự game studio trên Steam.\nMột Publisher quản lý N game của mình, tạo được Tournament cho game đó.\nTournament Manager được gộp vào Publisher để tránh phân quyền chéo.\n(Publisher chỉ quản lý game/tournament của chính họ - enforce tại application layer)'
}

Table users {
  id            bigint       [pk, increment]
  email         varchar(255) [not null, unique, note: 'Định danh đăng nhập duy nhất. Không thay đổi sau khi đăng ký.']
  username      varchar(50)  [not null, unique, note: 'URL-friendly slug. Dùng cho /api/v1/players/{username}. Ký tự: a-z, 0-9, dấu gạch ngang.']
  password_hash varchar(255) [not null]
  display_name  varchar(100) [not null]
  status        user_status  [not null, default: 'active']
  role_id       bigint       [not null]
  created_at    timestamptz  [not null]
  updated_at    timestamptz
  deleted_at    timestamptz  [note: 'Soft delete. null = đang hoạt động. Khi xóa tài khoản, đồng bộ set deleted_at trên player_profiles.']

  indexes {
    deleted_at [name: 'idx_users_deleted_at']
  }
}

Table tokens {
  id                 bigint       [pk, increment]
  user_id            bigint       [not null]
  access_token       text         [not null, unique, note: 'JWT Access Token. Lưu DB để hỗ trợ revoke chủ động trước khi hết hạn (blacklist).']
  refresh_token      varchar(500) [not null, unique]
  access_expires_at  timestamptz  [not null]
  refresh_expires_at timestamptz  [not null]
  revoked_at         timestamptz  [note: 'null = session đang active. Set khi user logout hoặc token bị thu hồi thủ công.']
  device_info        varchar(255) [note: 'User-Agent hoặc tên thiết bị. Hỗ trợ multi-device session management.']
  created_at         timestamptz  [not null]

  Note: 'Thay refresh_tokens: lưu cả Access + Refresh Token trên cùng 1 record (= 1 session đăng nhập).\nHard delete định kỳ cho các token đã revoked hoặc hết hạn (cleanup job).'
}

// ╔══════════════════════════════════════════╗
// ║              COMMUNITY                   ║
// ╚══════════════════════════════════════════╝

Table player_profiles {
  id         bigint       [pk, increment]
  user_id    bigint       [not null, unique, note: '1-1 với users. Tách để giữ Identity layer gọn: users = auth data, player_profiles = public display data.']
  avatar_url varchar(500)
  banner_url varchar(500)
  bio        text
  location   varchar(100)
  created_at timestamptz  [not null]
  updated_at timestamptz
  deleted_at timestamptz  [note: 'Soft delete. Đồng bộ với users.deleted_at khi xóa tài khoản.']
}

Table follows {
  follower_id  bigint        [not null]
  following_id bigint        [not null]
  status       follow_status [not null, default: 'following']
  created_at   timestamptz   [not null]

  indexes {
    (follower_id, following_id) [pk]
  }

  Note: 'Twitter-style follow: không cần duyệt (bỏ trạng thái pending).\nFriend logic: A follows B VÀ B follows A → xem là bạn bè. Tính tại application layer, không lưu trạng thái friend riêng.\nComposite PK thay vì surrogate key vì đây là bảng junction thuần túy.\nHard delete khi unfollow.'
}

Table presences {
  id              bigint          [pk, increment]
  user_id         bigint          [not null, unique]
  status          presence_status [not null, default: 'offline']
  current_game_id bigint          [note: 'null = không đang trong game cụ thể nào. Set khi user join match.']
  last_seen_at    timestamptz     [note: 'Cập nhật khi disconnect hoặc qua heartbeat.']
  updated_at      timestamptz     [not null]

  Note: 'Realtime presence, cập nhật qua SignalR. Upsert pattern: 1 record / user (không INSERT mới, chỉ UPDATE).\nKhông cần created_at vì bản chất là "trạng thái hiện tại".'
}

Table notifications {
  id             bigint              [pk, increment]
  user_id        bigint              [not null]
  type           varchar(50)         [not null, note: 'follow | match_invite | tournament | achievement']
  title          varchar(200)        [not null]
  message        text                [not null]
  status         notification_status [not null, default: 'unread']
  reference_type varchar(50)         [note: 'Polymorphic: tên bảng nguồn. VD: "matches", "tournaments", "achievements"']
  reference_id   bigint              [note: 'Polymorphic: ID bản ghi nguồn. Không có FK vì 1 cột không thể trỏ đến nhiều bảng khác nhau. Tính toàn vẹn đảm bảo tại application layer khi tạo notification.']
  created_at     timestamptz         [not null]
  read_at        timestamptz

  indexes {
    (user_id, status) [name: 'idx_notifications_user_status']
  }

  Note: 'Polymorphic reference (reference_type + reference_id): trade-off có chủ đích.\nƯu điểm: linh hoạt, hỗ trợ nhiều loại nguồn thông báo mà không cần thêm cột FK.\nNhược điểm: không có DB-level referential integrity. Bù lại bằng validation ở Service layer.\nHard delete khi status = archived.'
}

// ╔══════════════════════════════════════════╗
// ║                 GAME                     ║
// ╚══════════════════════════════════════════╝

Table games {
  id             bigint       [pk, increment]
  name           varchar(100) [not null, unique]
  slug           varchar(120) [not null, unique, note: 'URL-friendly. VD: "counter-strike-2". Dùng cho /api/v1/games/{slug}.']
  description    text
  is_active      boolean      [not null, default: true, note: 'false = tạm ẩn khỏi public listing nhưng dữ liệu vẫn còn. Khác với deleted_at.']
  secret_api_key varchar(255) [not null, unique, note: 'HMAC-SHA256 key cấp cho Publisher để game client ký request. Xem Achievement-Technical.md §4.1.']
  created_by     bigint       [not null, note: 'Publisher sở hữu game này. Publisher chỉ được quản lý game và tournament của chính mình (scoped authorization tại application layer).']
  created_at     timestamptz  [not null]
  updated_at     timestamptz
  deleted_at     timestamptz  [note: 'Soft delete: game bị xóa vẫn giữ lịch sử Match và Achievement đã unlock của người chơi.']

  indexes {
    is_active [name: 'idx_games_is_active']
    deleted_at [name: 'idx_games_deleted_at']
  }

  Note: 'is_active = tạm ẩn/hiện (có thể bật lại). deleted_at = xóa mềm vĩnh viễn (không hiển thị).\ncreated_by là Publisher assignment: không cần bảng trung gian vì 1 game thuộc đúng 1 Publisher.'
}

Table game_reviews {
  id         bigint       [pk, increment]
  game_id    bigint       [not null]
  user_id    bigint       [not null]
  rating     int          [not null, note: 'Thang điểm 1–5 sao. CHECK(rating >= 1 AND rating <= 5). Enforce bằng EF Core HasCheckConstraint trong Fluent API.']
  comment    text
  created_at timestamptz  [not null]
  updated_at timestamptz

  indexes {
    (game_id, user_id) [unique]
  }

  Note: 'Unique(game_id, user_id): mỗi user chỉ review 1 lần mỗi game. Cập nhật = UPDATE review đó.'
}

Table achievements {
  id              bigint       [pk, increment]
  game_id         bigint       [not null]
  achievement_key varchar(100) [not null, note: 'Code định danh duy nhất trong game. VD: ACH_WIN_FIRST_MATCH. Dùng trong API call từ game client.']
  name            varchar(150) [not null]
  description     text
  criteria        text         [note: 'Mô tả điều kiện để người chơi đọc hiểu (display-only). Backend KHÔNG parse hoặc biên dịch field này.']
  icon_url        varchar(500)
  target_stat_key varchar(100) [note: 'null = Direct Unlock. not null = Progressive Achievement. Phải khớp với player_stat_values.stat_key.']
  threshold_value int          [note: 'null = Direct Unlock. not null = ngưỡng tích lũy cần đạt để auto-unlock. VD: 100 (wins), 500 (kills).']
  is_active       boolean      [not null, default: true]
  created_at      timestamptz  [not null]
  deleted_at      timestamptz  [note: 'Soft delete: ẩn achievement không xóa lịch sử đã unlock của người chơi.']

  indexes {
    (game_id, achievement_key) [unique]
  }

  Note: 'criteria là display-only. Logic unlock dựa trên target_stat_key + threshold_value.\nXem Achievement-Technical.md để hiểu 2 luồng: Direct Unlock và Progressive Stat.'
}

Table player_achievements {
  player_profile_id bigint       [not null]
  achievement_id    bigint       [not null]
  unlocked_at       timestamptz  [not null]
  unlock_source     varchar(50)  [not null, note: 'system | admin | manual. Ghi nguồn để audit.']

  indexes {
    (player_profile_id, achievement_id) [pk]
  }

  Note: 'Composite PK vì đây là junction table. Hard delete được phép khi test.\nIdempotency: worker kiểm tra EXISTS trước khi INSERT để tránh duplicate.'
}

Table player_stat_values {
  id                bigint       [pk, increment]
  player_profile_id bigint       [not null]
  game_id           bigint       [not null]
  stat_key          varchar(100) [not null, note: 'VD: stat_total_kills, stat_matches_won. Phải khớp với achievements.target_stat_key để trigger auto-unlock.']
  current_value     int          [not null, default: 0, note: 'Giá trị tích lũy (monotonic counter). Chỉ tăng, không giảm.']
  created_at        timestamptz  [not null]
  updated_at        timestamptz  [not null]

  indexes {
    (player_profile_id, game_id, stat_key) [unique]
  }

  Note: 'Key-value store cho Achievement tracking. KHÁC với player_statistics:\n- player_stat_values: stat tùy chỉnh do game định nghĩa, dùng để tính Achievement\n- player_statistics: thống kê chuẩn của platform (total_matches, wins...), dùng cho hiển thị profile'
}

// ╔══════════════════════════════════════════╗
// ║           TEAM & TOURNAMENT              ║
// ╚══════════════════════════════════════════╝

Table teams {
  id          bigint       [pk, increment]
  game_id     bigint       [not null, note: '1 team chỉ thuộc 1 game. Business Rule "1 player chỉ ở 1 team/game" enforce tại application layer.']
  name        varchar(120) [not null]
  tag         varchar(20)  [note: 'Short tag hiển thị. VD: TGL, VER. Có thể null.']
  description text
  created_by  bigint       [not null]
  created_at  timestamptz  [not null]
  updated_at  timestamptz
  deleted_at  timestamptz  [note: 'Soft delete.']

  indexes {
    (game_id, name) [unique]
  }
}

Table team_members {
  team_id           bigint       [not null]
  player_profile_id bigint       [not null]
  role              varchar(30)  [not null, default: 'member', note: 'member | captain']
  joined_at         timestamptz  [not null]

  indexes {
    (team_id, player_profile_id) [pk]
  }

  Note: 'Quan hệ: Player 1-N TeamMember N-1 Team N-1 Game.\n\nBusiness Rule "1 player chỉ ở 1 team trong cùng 1 game":\ngame_id nằm ở bảng teams, không thể đặt UNIQUE(player_profile_id, game_id) trực tiếp ở đây.\nEnforce tại application layer: kiểm tra trước khi INSERT team_member.'
}

Table tournaments {
  id          bigint              [pk, increment]
  game_id     bigint              [not null]
  name        varchar(150)        [not null]
  description text
  status      tournament_status   [not null, default: 'draft']
  format      tournament_format   [not null]
  max_teams   int                 [note: 'null = không giới hạn số team.']
  max_players int                 [note: 'null = không giới hạn. Dùng khi format là solo/1v1.']
  start_at    timestamptz
  end_at      timestamptz
  created_by  bigint              [not null, note: 'Phải là Publisher sở hữu game tương ứng. Scoped authorization tại application layer.']
  created_at  timestamptz         [not null]
  updated_at  timestamptz
  deleted_at  timestamptz         [note: 'Soft delete.']
}

Table tournament_registrations {
  id            bigint              [pk, increment]
  tournament_id bigint              [not null]
  team_id       bigint              [not null]
  status        registration_status [not null, default: 'pending']
  registered_at timestamptz         [not null]
  reviewed_by   bigint              [note: 'null = chưa có ai xem xét. FK đến users (Publisher/Admin).']
  reviewed_at   timestamptz

  indexes {
    (tournament_id, team_id) [unique]
  }

  Note: 'Unique(tournament_id, team_id): 1 team chỉ đăng ký 1 lần mỗi tournament.'
}

// ╔══════════════════════════════════════════╗
// ║                MATCH                     ║
// ╚══════════════════════════════════════════╝

Table matches {
  id            bigint       [pk, increment]
  game_id       bigint       [not null]
  tournament_id bigint       [note: 'null = casual match ngoài tournament.']
  status        match_status [not null, default: 'draft']
  mode          match_mode   [not null]
  started_at    timestamptz
  ended_at      timestamptz
  created_by    bigint       [not null, note: 'Player tạo match hoặc Publisher/Admin tạo match trong tournament. NOT NULL: luôn cần 1 user chịu trách nhiệm.']
  created_at    timestamptz  [not null]
  updated_at    timestamptz
}

Table match_participants {
  id                bigint        [pk, increment]
  match_id          bigint        [not null]
  participant_type  varchar(20)   [not null, note: '"player" hoặc "team". Xác định FK nào được dùng.']
  player_profile_id bigint        [note: 'NOT NULL khi participant_type = "player". NULL khi participant_type = "team".']
  team_id           bigint        [note: 'NOT NULL khi participant_type = "team". NULL khi participant_type = "player".']
  score             decimal(18,2)
  ranking           int           [note: 'Thứ hạng trong match. 1 = nhất. null = chưa kết thúc.']
  elo_delta         int           [note: 'Thay đổi ELO sau match. null = game không dùng ELO.']
  result            varchar(20)   [note: 'win | lose | draw | quit']
  created_at        timestamptz   [not null]

  Note: '''CHECK constraint cần thêm qua EF Core Fluent API HasCheckConstraint:
  (participant_type = 'player' AND player_profile_id IS NOT NULL AND team_id IS NULL)
  OR
  (participant_type = 'team' AND team_id IS NOT NULL AND player_profile_id IS NULL)

  Mục đích: tránh record vô nghĩa (cả 2 đều null, hoặc cả 2 có giá trị).
  Sử dụng surrogate PK (id) thay vì composite vì match_participants có thể cần tham chiếu từ bảng khác.'''
}

// ╔══════════════════════════════════════════╗
// ║       LEADERBOARD & STATISTICS           ║
// ╚══════════════════════════════════════════╝

Table leaderboards {
  id            bigint            [pk, increment]
  game_id       bigint            [note: 'null khi scope = global.']
  tournament_id bigint            [note: 'null khi scope != tournament.']
  scope         leaderboard_scope [not null]
  name          varchar(150)      [not null]
  description   text
  is_active     boolean           [not null, default: true]
  created_at    timestamptz       [not null]
  updated_at    timestamptz
}

Table leaderboard_entries {
  id                bigint        [pk, increment]
  leaderboard_id    bigint        [not null]
  player_profile_id bigint        [not null]
  score             decimal(18,2) [not null, default: 0, note: 'Điểm xếp hạng. Cập nhật realtime qua Redis Sorted Set → Write-Behind Worker → PostgreSQL. Xem Database-Design.md.']
  rank              int           [note: 'Cache thứ hạng hiện tại từ Redis. null = chưa xếp hạng.']
  updated_at        timestamptz   [not null]

  indexes {
    (leaderboard_id, player_profile_id) [unique]
    (leaderboard_id, score) [name: 'idx_leaderboard_score']
  }

  Note: 'Chỉ lưu score và rank. KHÔNG lưu total_matches, wins, losses ở đây để tránh duplicate với player_statistics.\nThống kê chi tiết → xem player_statistics.\n\nLeaderboard strategy: Redis Sorted Set (realtime) → Background Worker (batch sync) → PostgreSQL (persistent).\nXem Database-Design.md §Leaderboard Strategy.'
}

Table player_statistics {
  id                bigint        [pk, increment]
  player_profile_id bigint        [not null]
  game_id           bigint        [not null, note: 'NOT NULL: thống kê luôn gắn với 1 game cụ thể. Thống kê toàn hệ thống tính tổng tại application layer, không lưu riêng.']
  total_matches     int           [not null, default: 0]
  total_wins        int           [not null, default: 0]
  total_losses      int           [not null, default: 0]
  total_draws       int           [not null, default: 0]
  total_score       decimal(18,2) [not null, default: 0]
  play_time_minutes int           [not null, default: 0]
  updated_at        timestamptz   [not null]

  indexes {
    (player_profile_id, game_id) [unique]
  }

  Note: 'Aggregate stats cho hiển thị profile và Match History.\nKHÁC với player_stat_values: bảng này là thống kê chuẩn của platform; player_stat_values là key-value store cho Achievement tracking.'
}

// ╔══════════════════════════════════════════╗
// ║              REFERENCES                  ║
// ╚══════════════════════════════════════════╝

// ── Identity ──
Ref: users.role_id > roles.id [delete: restrict]
  // Không xóa được Role khi còn User thuộc Role đó

Ref: tokens.user_id > users.id [delete: cascade]
  // Xóa User → xóa toàn bộ session token

Ref: player_profiles.user_id > users.id [delete: restrict]
  // Không hard-delete User khi còn profile (dùng soft delete thay)

// ── Community ──
Ref: follows.follower_id > player_profiles.id [delete: cascade]
Ref: follows.following_id > player_profiles.id [delete: cascade]
Ref: presences.user_id > users.id [delete: cascade]
Ref: presences.current_game_id > games.id [delete: set null]
  // Game bị xóa → set current_game_id = null (user vẫn online)
Ref: notifications.user_id > users.id [delete: cascade]

// ── Game ──
Ref: games.created_by > users.id [delete: restrict]
  // Không xóa được Publisher khi còn game họ sở hữu

Ref: game_reviews.game_id > games.id [delete: cascade]
Ref: game_reviews.user_id > users.id [delete: cascade]
Ref: achievements.game_id > games.id [delete: restrict]
  // Không xóa Game khi còn Achievement chưa được soft-delete

Ref: player_achievements.player_profile_id > player_profiles.id [delete: cascade]
Ref: player_achievements.achievement_id > achievements.id [delete: restrict]
  // Không xóa Achievement khi còn người chơi đã unlock

Ref: player_stat_values.player_profile_id > player_profiles.id [delete: cascade]
Ref: player_stat_values.game_id > games.id [delete: restrict]

// ── Team & Tournament ──
Ref: teams.game_id > games.id [delete: restrict]
Ref: teams.created_by > users.id [delete: restrict]
Ref: team_members.team_id > teams.id [delete: cascade]
Ref: team_members.player_profile_id > player_profiles.id [delete: cascade]
Ref: tournaments.game_id > games.id [delete: restrict]
Ref: tournaments.created_by > users.id [delete: restrict]
Ref: tournament_registrations.tournament_id > tournaments.id [delete: restrict]
  // Không xóa Tournament khi còn đăng ký (dùng cancelled status thay)
Ref: tournament_registrations.team_id > teams.id [delete: restrict]
Ref: tournament_registrations.reviewed_by > users.id [delete: set null]
  // Reviewer bị xóa → set null, vẫn giữ thông tin duyệt

// ── Match ──
Ref: matches.game_id > games.id [delete: restrict]
Ref: matches.tournament_id > tournaments.id [delete: set null]
  // Tournament bị xóa → match trở thành casual match
Ref: matches.created_by > users.id [delete: restrict]
Ref: match_participants.match_id > matches.id [delete: cascade]
Ref: match_participants.player_profile_id > player_profiles.id [delete: restrict]
  // Không xóa Player khi còn trong Match history
Ref: match_participants.team_id > teams.id [delete: restrict]

// ── Leaderboard & Statistics ──
Ref: leaderboards.game_id > games.id [delete: restrict]
Ref: leaderboards.tournament_id > tournaments.id [delete: cascade]
  // Tournament bị xóa → xóa luôn Leaderboard của tournament đó
Ref: leaderboard_entries.leaderboard_id > leaderboards.id [delete: cascade]
Ref: leaderboard_entries.player_profile_id > player_profiles.id [delete: cascade]
Ref: player_statistics.player_profile_id > player_profiles.id [delete: cascade]
Ref: player_statistics.game_id > games.id [delete: restrict]
```
