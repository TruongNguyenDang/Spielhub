using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Spielhub.Data;
using Spielhub.DTOs.Games;

namespace Spielhub.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GamesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public GamesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/games
        [HttpGet]
        public async Task<IActionResult> GetGames([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            // Tạm thời hardcode data để test (bạn có thể tự sửa thành gọi _context.Games...)
            var dummyData = new List<GameResponseDto>
            {
                new GameResponseDto 
                { 
                    Id = 1, 
                    Name = "Valorant", 
                    Slug = "valorant", 
                    Description = "Tactical Shooter", 
                    PublisherName = "Riot Games",
                    IsActive = true 
                },
                new GameResponseDto 
                { 
                    Id = 2, 
                    Name = "League of Legends", 
                    Slug = "lol", 
                    Description = "MOBA", 
                    PublisherName = "Riot Games",
                    IsActive = true
                }
            };

            return Ok(new 
            { 
                Data = dummyData, 
                Page = page, 
                PageSize = pageSize, 
                TotalItems = 2 
            });
        }

        // POST: api/games
        [HttpPost]
        public async Task<IActionResult> CreateGame()
        {
            // Tự triển khai Create Game ở đây
            return Ok("Created");
        }

        // POST: api/games/upload
        [HttpPost("upload")]
        public async Task<IActionResult> UploadImage(IFormFile file)
        {
            if (file == null || file.Length == 0) return BadRequest("File is missing.");
            
            // TODO: Xử lý lưu file
            return Ok(new { FileName = file.FileName, Size = file.Length });
        }

        // GET: api/games/export
        [HttpGet("export")]
        public async Task<IActionResult> ExportExcel()
        {
            // TODO: Triển khai stream export excel không lưu file vào ổ cứng
            // Ví dụ dùng EPPlus hoặc ClosedXML ghi vào MemoryStream rồi File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "games.xlsx")
            return Ok("Export API Placeholder");
        }
    }
}
