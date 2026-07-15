```dbml
Project SpielHub {
  database_type: "PostgreSQL"
  Note: "Draft ERD for backend learning project"
}

Enum user_status {
  active
  inactive
  banned
}

Enum follow_status {
  pending
  accepted
  blocked
}

Enum match_status {
  draft
  scheduled
  in_progress
  completed
  cancelled
}

Enum tournament_status {
  draft
  registration_open
  ongoing
  completed
  cancelled
}

Enum notification_status {
  unread
  read
  archived
}

Enum leaderboard_scope {
  global
  game
  tournament
  season
}

Table roles {
  id uuid [pk]
  name varchar(50) [not null, unique]
  description varchar(255)
  created_at timestamp [not null]
  updated_at timestamp
}

Table users {
  id uuid [pk]
  email varchar(255) [not null, unique]
  password_hash varchar(255) [not null]
  display_name varchar(100) [not null]
  status user_status [not null, default: 'active']
  role_id uuid [not null]
  created_at timestamp [not null]
  updated_at timestamp
}

Table refresh_tokens {
  id uuid [pk]
  user_id uuid [not null]
  token varchar(500) [not null, unique]
  expires_at timestamp [not null]
  revoked_at timestamp
  created_at timestamp [not null]
}

Table player_profiles {
  id uuid [pk]
  user_id uuid [not null, unique]
  avatar_url varchar(500)
  banner_url varchar(500)
  bio text
  location varchar(100)
  created_at timestamp [not null]
  updated_at timestamp
}

Table follows {
  follower_id uuid [not null]
  following_id uuid [not null]
  status follow_status [not null, default: 'accepted']
  created_at timestamp [not null]

  indexes {
    (follower_id, following_id) [pk]
  }
}

Table presences {
  id uuid [pk]
  user_id uuid [not null, unique]
  status varchar(30) [not null] // online, offline, in_match, away
  current_game_id uuid
  last_seen_at timestamp
  updated_at timestamp [not null]
}

Table notifications {
  id uuid [pk]
  user_id uuid [not null]
  type varchar(50) [not null]
  title varchar(200) [not null]
  message text [not null]
  status notification_status [not null, default: 'unread']
  reference_type varchar(50)
  reference_id uuid
  created_at timestamp [not null]
  read_at timestamp
}

Table games {
  id uuid [pk]
  name varchar(100) [not null, unique]
  slug varchar(120) [not null, unique]
  description text
  is_active boolean [not null, default: true]
  created_by uuid
  created_at timestamp [not null]
  updated_at timestamp
}

Table game_reviews {
  id uuid [pk]
  game_id uuid [not null]
  user_id uuid [not null]
  rating int [not null]
  comment text
  created_at timestamp [not null]
  updated_at timestamp

  indexes {
    (game_id, user_id) [unique]
  }
}

Table achievements {
  id uuid [pk]
  game_id uuid [not null]
  code varchar(100) [not null]
  name varchar(150) [not null]
  description text
  icon_url varchar(500)
  criteria text
  is_active boolean [not null, default: true]
  created_at timestamp [not null]

  indexes {
    (game_id, code) [unique]
  }
}

Table player_achievements {
  player_profile_id uuid [not null]
  achievement_id uuid [not null]
  unlocked_at timestamp [not null]
  unlocked_by varchar(50) // system, admin, manual

  indexes {
    (player_profile_id, achievement_id) [pk]
  }
}

Table teams {
  id uuid [pk]
  game_id uuid [not null]
  name varchar(120) [not null]
  tag varchar(20)
  description text
  created_by uuid
  created_at timestamp [not null]
  updated_at timestamp

  indexes {
    (game_id, name) [unique]
  }
}

Table team_members {
  team_id uuid [not null]
  player_profile_id uuid [not null]
  role varchar(30) [not null, default: 'member']
  joined_at timestamp [not null]

  indexes {
    (team_id, player_profile_id) [pk]
  }
}

Table tournaments {
  id uuid [pk]
  game_id uuid [not null]
  name varchar(150) [not null]
  description text
  status tournament_status [not null, default: 'draft']
  format varchar(50) [not null] // 1v1, team, swiss, knockout...
  max_teams int
  max_players int
  start_at timestamp
  end_at timestamp
  created_by uuid
  created_at timestamp [not null]
  updated_at timestamp
}

Table tournament_registrations {
  id uuid [pk]
  tournament_id uuid [not null]
  team_id uuid [not null]
  status varchar(30) [not null] // pending, approved, rejected, withdrawn
  registered_at timestamp [not null]
  reviewed_by uuid
  reviewed_at timestamp

  indexes {
    (tournament_id, team_id) [unique]
  }
}

Table matches {
  id uuid [pk]
  game_id uuid [not null]
  tournament_id uuid
  status match_status [not null, default: 'draft']
  mode varchar(50) [not null] // solo, 1v1, team
  started_at timestamp
  ended_at timestamp
  created_by uuid
  created_at timestamp [not null]
  updated_at timestamp
}

Table match_participants {
  id uuid [pk]
  match_id uuid [not null]
  participant_type varchar(20) [not null] // player, team
  player_profile_id uuid
  team_id uuid
  score decimal(18,2)
  ranking int
  elo_delta int
  result varchar(20) // win, lose, draw, quit
  created_at timestamp [not null]
}

Table leaderboards {
  id uuid [pk]
  game_id uuid
  tournament_id uuid
  scope leaderboard_scope [not null]
  name varchar(150) [not null]
  description text
  is_active boolean [not null, default: true]
  created_at timestamp [not null]
  updated_at timestamp
}

Table leaderboard_entries {
  id uuid [pk]
  leaderboard_id uuid [not null]
  player_profile_id uuid [not null]
  score decimal(18,2) [not null, default: 0]
  rank int
  total_matches int [not null, default: 0]
  wins int [not null, default: 0]
  losses int [not null, default: 0]
  draws int [not null, default: 0]
  updated_at timestamp [not null]

  indexes {
    (leaderboard_id, player_profile_id) [unique]
  }
}

Table player_statistics {
  id uuid [pk]
  player_profile_id uuid [not null]
  game_id uuid
  total_matches int [not null, default: 0]
  total_wins int [not null, default: 0]
  total_losses int [not null, default: 0]
  total_draws int [not null, default: 0]
  total_score decimal(18,2) [not null, default: 0]
  play_time_minutes int [not null, default: 0]
  updated_at timestamp [not null]

  indexes {
    (player_profile_id, game_id) [unique]
  }
}

Ref: users.role_id > roles.id
Ref: refresh_tokens.user_id > users.id
Ref: player_profiles.user_id > users.id
Ref: follows.follower_id > player_profiles.id
Ref: follows.following_id > player_profiles.id
Ref: presences.user_id > users.id
Ref: presences.current_game_id > games.id
Ref: notifications.user_id > users.id
Ref: games.created_by > users.id
Ref: game_reviews.game_id > games.id
Ref: game_reviews.user_id > users.id
Ref: achievements.game_id > games.id
Ref: player_achievements.player_profile_id > player_profiles.id
Ref: player_achievements.achievement_id > achievements.id
Ref: teams.game_id > games.id
Ref: teams.created_by > users.id
Ref: team_members.team_id > teams.id
Ref: team_members.player_profile_id > player_profiles.id
Ref: tournaments.game_id > games.id
Ref: tournaments.created_by > users.id
Ref: tournament_registrations.tournament_id > tournaments.id
Ref: tournament_registrations.team_id > teams.id
Ref: tournament_registrations.reviewed_by > users.id
Ref: matches.game_id > games.id
Ref: matches.tournament_id > tournaments.id
Ref: matches.created_by > users.id
Ref: match_participants.match_id > matches.id
Ref: match_participants.player_profile_id > player_profiles.id
Ref: match_participants.team_id > teams.id
Ref: leaderboards.game_id > games.id
Ref: leaderboards.tournament_id > tournaments.id
Ref: leaderboard_entries.leaderboard_id > leaderboards.id
Ref: leaderboard_entries.player_profile_id > player_profiles.id
Ref: player_statistics.player_profile_id > player_profiles.id
Ref: player_statistics.game_id > games.id
```
