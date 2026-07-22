using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Mvc;
using Spielhub.DTOs.Games;
using Spielhub.Services.Interfaces.Files;
using Spielhub.Services.Interfaces.Games;

namespace Spielhub.Controllers.Game
{
    [ApiController]
    [Route("api/games")]
    public class GamesController : ControllerBase
    {
        private readonly IGameService _gameService;
        private readonly IFileService _fileService;
        public GamesController(IGameService gameService, IFileService fileService)
        {
            _gameService = gameService;
            _fileService = fileService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
            => Ok(await _gameService.GetGamesAsync(page, pageSize));

        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetById([FromRoute] long id)
        {
            var game = await _gameService.GetGameByIdAsync(id);
            return game is null ? NotFound() : Ok(game);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] GameCreateUpdateDto dto)
        {
            var created = await _gameService.CreateGameAsync(dto);
            return CreatedAtAction(nameof(GetById), new {id = created!.Id}, created);
        }

        [HttpPut("{id:long}")]
        public async Task<IActionResult> Update([FromRoute] long id, [FromBody] GameCreateUpdateDto dto)
        {
            var updated = await _gameService.UpdateGameAsync(id, dto);
            return updated is null ? NotFound() : Ok(updated);
        }

        [HttpDelete("{id:long}")]
        public async Task<IActionResult> Delete([FromRoute] long id)
        {
            var ok =  await _gameService.DeleteGameAsync(id);
            return ok ? NoContent() : NotFound();
        }

        [HttpGet("export")]
        public async Task<IActionResult> ExportGames()
        {
            var pagedResult = await _gameService.GetGamesAsync(1, 1000);
            var (fileData, contentType, fileName) = await _fileService.ExportGamesExcelAsync(pagedResult.Items);

            return File(fileData, contentType, fileName);
        }
    }
}

