using Microsoft.AspNetCore.Mvc;
using Spielhub.Services.Interfaces.Files;

namespace Spielhub.Controllers
{
    [ApiController]
    [Route("api/files")]
    public class FilesController : ControllerBase
    {
        private readonly IFileService _fileService;
        public FilesController(IFileService fileService)
        {
            _fileService = fileService;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> UploadFile([FromForm] IFormFile file, [FromForm] string prefix)
        {
            try
            {
                var savedFileName = await _fileService.UploadFileAsync(file, prefix);
                return Ok(new {FileName = savedFileName});
            }catch(ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpGet("presign-url")]
        public async Task<IActionResult> GetPresignUrl([FromQuery] string fileName, [FromForm] string prefix)
        {
            if (string.IsNullOrWhiteSpace(fileName)) return BadRequest("FileName is required");
            var url = await _fileService.GeneratePresignedUploadUrlAsync(fileName, prefix);
            return Ok(new {UploadUrl = url});
        }

        [HttpGet("download/{filename}")]
        public async Task<IActionResult> DownloadFile([FromRoute] string filename)
        {
            try
            {
                var (fileData, contentType) = await _fileService.DownloadFileAsync(filename);
                return File(fileData, contentType, filename);
            }catch(FileNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}

