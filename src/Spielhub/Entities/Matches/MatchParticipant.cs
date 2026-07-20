using Spielhub.Common;
using Spielhub.Entities.Identity;
using Spielhub.Entities.Tournaments;
using Spielhub.Enums;

namespace Spielhub.Entities.Matches
{
    public class MatchParticipant : BaseEntity
    {
        public long MatchId { get; private set; }
        public ParticipantType Type { get; private set; }
        // Nếu type = Player là người chơi đơn lẻ (casual, ranked)
        public long? UserProfileId { get; private set; }
        public long? TeamId { get; private set; } // Nếu type là TournamentTeam
        public int? MatchGroupIndex { get; private set; } // khi Type=Player nhưng có chơi chế độ ghép team
        public ParticipantRole? Role { get; private set; } // chỉ khi Type = Player

        public decimal? Score { get; private set; }
        public int? Ranking { get; private set; }
        public int? EloDelta { get; private set; }
        public MatchResult? Result { get; private set; }  // nullable — null cho đến khi match kết thúc

        // Navigation 1 chiều: MatchParticipant không giữ tham chiếu ngược về Match
        // (Match là bên Cha — Composition: Match ◆─ MatchParticipant)
        public virtual UserProfile? UserProfile { get; private set; }
        public virtual Team? Team { get; private set; }

        protected MatchParticipant() {}
        public static MatchParticipant CreateForPlayer(long matchId, long userProfileId, int? matchGroupIndex = null,  ParticipantRole role = ParticipantRole.Member)
        {
            return new MatchParticipant
            {
                MatchId = matchId,
                Type = ParticipantType.Player,
                MatchGroupIndex = matchGroupIndex,
                Role = role,
                UserProfileId = userProfileId,
            };
        }
        public static MatchParticipant CreateForTeam(long matchId, long teamId)
        {
            return new MatchParticipant
            {
                MatchId = matchId,
                Type = ParticipantType.TournamentTeam,
                Role = null,
                TeamId = teamId,
                MatchGroupIndex = null,
            };
        }
        public void RecordResult(decimal score, int ranking, MatchResult result, int? eloDelta)
        {
            Score = score;
            Ranking = ranking;
            Result = result;
            EloDelta = eloDelta;
            UpdatedAt = DateTimeOffset.UtcNow;
        }
    }
}