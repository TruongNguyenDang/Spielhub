using Microsoft.EntityFrameworkCore;
using Spielhub.Data;
using Spielhub.Entities.Games;
using Spielhub.Repositories.Interfaces;

namespace Spielhub.Repositories.Implementations
{
    public class GameRepository : GenericRepository<Game>, IGameRepository
    {
        public GameRepository(AppDbContext context) : base(context) {}

        public async Task<IEnumerable<Game>> GetGamesWithPublisherAsync()
        {
            return await DbSet
                .Include(g => g.Publisher)
                .ToListAsync();
        }
    }
}