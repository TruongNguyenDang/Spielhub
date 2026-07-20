using Microsoft.EntityFrameworkCore;
using Spielhub.Entities.Community;
using Spielhub.Entities.Games;
using Spielhub.Entities.Identity;
using Spielhub.Entities.Matches;
using Spielhub.Entities.Rankings;
using Spielhub.Entities.Tournaments;

namespace Spielhub.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

        // Identify
        public DbSet<User> Users => Set<User>();
        public DbSet<Token> Tokens => Set<Token>();

        // Community
        public DbSet<UserProfile> UserProfiles => Set<UserProfile>();
        // public DbSet<Follow> Follows => Set<Follow>();
        // public DbSet<Presence> Presences => Set<Presence>();
        // public DbSet<Notification> Notifications => Set<Notification>();

        // Game
        public DbSet<Game> Games => Set<Game>();
        // public DbSet<GameReview> GameReviews => Set<GameReview>();
        // public DbSet<Achievement> Achievements => Set<Achievement>();
        // public DbSet<PlayerAchievement> PlayerAchievements => Set<PlayerAchievement>();
        // public DbSet<PlayerStatic> PlayerStatics => Set<PlayerStatic>();
        // public DbSet<PlayerStatValue> PlayerStatValues => Set<PlayerStatValue>();

        // Tournament
        // public DbSet<Team> Teams => Set<Team>();
        // public DbSet<TeamMember> TeamMembers => Set<TeamMember>();
        // public DbSet<Tournament> Tournaments => Set<Tournament>();
        // public DbSet<TournamnentRegistration> TournamnentRegistrations => Set<TournamnentRegistration>();

        // Match
        // public DbSet<Match> Matches => Set<Match>();
        // public DbSet<MatchParticipant> MatchParticipants => Set<MatchParticipant>();

        // Ranking
        // public DbSet<Leaderboard> Leaderboards => Set<Leaderboard>();
        // public DbSet<LeaderboardEntry> LeaderboardEntries => Set<LeaderboardEntry>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
    }
}