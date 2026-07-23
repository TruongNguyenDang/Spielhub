using ClosedXML.Excel;
using Spielhub.DTOs.Common;
using Spielhub.DTOs.Games;
using Spielhub.Entities.Games;
using Spielhub.Repositories.Interfaces;
using Spielhub.Services.Interfaces.Games;

namespace Spielhub.Services.Implementations.Games
{
    public class GameService : IGameService
    {
        private readonly IGameRepository _gameRepository;
        // inject IGameRepository
        public GameService(IGameRepository gameRepository)
        {
            _gameRepository = gameRepository;
        }

        public async Task<PagedResult<GameResponseDto>> GetGamesAsync(int page, int pageSize)
        {
            // dang dung eager loading
            var games = await _gameRepository.GetGamesWithPublisherAsync();
            // Tam thoi phan tran tren RAM
            var pagedGames = games.Skip((page -1) + pageSize).Take(pageSize).ToList();
            var dtos = pagedGames.Select(g => new GameResponseDto()
            {
                Id = g.Id, Name = g.Name, Slug = g.Slug,
                Description = g.Description, IsActive = g.IsActive
            }).ToList();

            return new PagedResult<GameResponseDto>()
            {
                Items = dtos,
                TotalCount = games.Count(),
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<GameResponseDto?> GetGameByIdAsync(long id)
        {
            // do ham GetByIdAsync ko include nen phai lazy load them Publisher
            var game = await _gameRepository.GetByIdAsync(id);
            if(game == null) return null;

            return new GameResponseDto
            {
                Id = game.Id,
                Name = game.Name,
                Slug = game.Slug,
                Description = game.Description,
                IsActive = game.IsActive,
                PublisherName = game.Publisher?.DisplayName ?? "Unknown Publisher"
            };
        }

        public async Task<GameResponseDto?> CreateGameAsync(GameCreateUpdateDto dto)
        {
            long mockUserId = 1;
            var game = new Game(dto.Name, dto.Slug, dto.Description, mockUserId, dto.SecretApiKey);

            await _gameRepository.AddAsync(game);
            await _gameRepository.SaveChangeAsync();

            return new GameResponseDto
            {
                Id = game.Id,
                Name = game.Name,
                Slug = game.Slug,
                Description = game.Description,
                IsActive = game.IsActive
            };
        }

        public async Task<GameResponseDto?> UpdateGameAsync(long id, GameCreateUpdateDto dto)
        {
            var game = await _gameRepository.GetByIdAsync(id);
            if(game is null) return null;
            game.UpDateInfor(dto.Name, dto.Description);

            _gameRepository.Update(game);
            await _gameRepository.SaveChangeAsync();

            return new GameResponseDto
            {
                Id = game.Id,
                Name = game.Name,
                Slug = game.Slug,
                Description = game.Description,
                IsActive = game.IsActive
            };
        }

        public async Task<bool> DeleteGameAsync(long id)
        {
            var game = await _gameRepository.GetByIdAsync(id);
            if(game is null) return false;
            
            _gameRepository.Delete(game);
            return await _gameRepository.SaveChangeAsync();
        }

        public async Task<(byte[] FileData, string Contentype, string FileName)> ExportGamesExcelAsync(IEnumerable<GameResponseDto> games)
        {
            var templateFolder = Path.Combine(Directory.GetCurrentDirectory(), "Templates");
            var templatePath = Path.Combine(templateFolder, "game_template.xlsx");
            if (!File.Exists(templatePath))
            {
                Directory.CreateDirectory(templateFolder);
                using var tempWb = new XLWorkbook();
                var tempWs = tempWb.AddWorksheet("Games");
                tempWs.Cell(1, 1).Value = "ID";
                tempWs.Cell(1, 2).Value = "Name";
                tempWs.Cell(1, 3).Value = "Slug";
                tempWs.Cell(1, 4).Value = "Desciption";
                tempWb.SaveAs(templatePath);
            }
            using var workbook = new XLWorkbook(templatePath);
            var worksheet = workbook.Worksheet(1);
            int currentRow = 2;
            foreach(var game in games)
            {
                worksheet.Cell(currentRow, 1).Value = game.Id;
                worksheet.Cell(currentRow, 2).Value = game.Name;
                worksheet.Cell(currentRow, 3).Value = game.Slug;
                worksheet.Cell(currentRow, 4).Value = game.Description;
                currentRow++;
            }
            // Ghi ra RAM
            using var stream = new MemoryStream();
            workbook.SaveAs(stream);

            var contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            var fileName = $"Games_Export_{DateTime.Now:yyyy MMMM dd HHmmss}.xlsx";
            // Luong byte tu RAM
            return (stream.ToArray(), contentType, fileName);
        }
    }
}

