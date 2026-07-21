using Spielhub.DTOs.Common;
using Spielhub.DTOs.Games;
using Spielhub.Services.Interfaces.Games;

namespace Spielhub.Services.Implementations.Games
{
    public class GameService : IGameService
    {
        public Task<PagedResult<GameResponseDto>> GetGamesAsync(int page, int pageSize)
        {
            var items = Store.Skip((page - 1) * pageSize).Take(pageSize);
            return Task.FromResult(new PagedResult<GameResponseDto>
            {
                Items = items,
                TotalCount = Store.Count,
                Page = page,
                PageSize = pageSize
            });
        }

        public Task<GameResponseDto?> GetGameByIdAsync(long id)
        => Task.FromResult(Store.FirstOrDefault(g => g.Id == id));

        public Task<GameResponseDto?> CreateGameAsync(GameCreateUpdateDto dto)
        {
            var game = new GameResponseDto()
            {
                Id = ++_nextId,
                Name = dto.Name,
                Slug = dto.Slug,
                Description = dto.Description,
                IsActive = true
            };
            Store.Add(game);
            return Task.FromResult<GameResponseDto?>(game);
        }

        public Task<GameResponseDto?> UpdateGameAsync(long id, GameCreateUpdateDto dto)
        {
            var game = Store.FirstOrDefault(g => g.Id == id);
            if(game is null)
            {
                return Task.FromResult(game);
            }
            game.Name = dto.Name;
            game.Description = dto.Description;
            game.Slug = dto.Slug;
            return Task.FromResult<GameResponseDto?>(game);
        }

        public Task<bool> DeleteGameAsync(long id)
        {
            var game = Store.FirstOrDefault(g => g.Id == id);
            if(game is null) return Task.FromResult(false);
            Store.Remove(game);
            return Task.FromResult(true);
        }

        private static readonly List<GameResponseDto> Store = new()
        {
            new() {Id = 1, Name = "Valorant", Slug = "valorant", Description = "Tactical shooter", IsActive = true },
            new() { Id = 2, Name = "League of Legends", Slug = "lol", Description = "MOBA", IsActive = true }
        };
        private static long _nextId = 2;
    }
}

