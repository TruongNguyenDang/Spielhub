using Spielhub.DTOs.Common;
using Spielhub.DTOs.Games;

namespace Spielhub.Services.Interfaces.Games
{
    public interface IGameService
    {
        Task<PagedResult<GameResponseDto>> GetGamesAsync(int page, int pageSize);
        Task<GameResponseDto?> GetGameByIdAsync(long id);
        Task<GameResponseDto?> CreateGameAsync(GameCreateUpdateDto dto);
        Task<GameResponseDto?> UpdateGameAsync(long id, GameCreateUpdateDto dto);
        Task<bool> DeleteGameAsync(long id);
        Task<(byte[] FileData, string Contentype, string FileName)> ExportGamesExcelAsync(IEnumerable<GameResponseDto> games);
    }
}
