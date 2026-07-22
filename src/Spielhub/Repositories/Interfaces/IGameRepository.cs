using Spielhub.Entities.Games;

namespace Spielhub.Repositories.Interfaces
{
    public interface IGameRepository : IGenericRepository<Game>
    {
        Task<IEnumerable<Game>> GetGamesWithPublisherAsync();
    }
}

