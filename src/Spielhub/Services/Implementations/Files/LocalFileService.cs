using ClosedXML.Excel;
using Spielhub.DTOs.Games;
using Spielhub.Services.Interfaces.Files;

namespace Spielhub.Services.Implementations.Files
{
    public class LocalFileService : IFileService
    {
        private readonly string _uploadFolder;
        public LocalFileService()
        {
            _uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "uploads");
            if (!Directory.Exists(_uploadFolder))
            {
                Directory.CreateDirectory(_uploadFolder);
            }
        }

        public async Task<string> UploadFileAsync(IFormFile file)
        {
            if(file == null || file.Length == 0)
            {
                throw new ArgumentException("File is empty or null");
            }
            var extension = Path.GetExtension(file.FileName);
            var newFileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(_uploadFolder, newFileName);
            // Dung FileStream de luu file xuong o cung
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
            return newFileName;
        }

        public async Task<(byte[] FileData, string ContentType)> DownloadFileAsync(string fileName)
        {
            var filePath = Path.Combine(_uploadFolder, fileName);
            if(!File.Exists(filePath)) throw new FileNotFoundException("File not found on server");
            var fileBytes = await File.ReadAllBytesAsync(filePath);

            return (fileBytes, "application/octet-stream");
            // hard code kiểu content type trả về bằng octet-stream để trình duyệt luôn tải file xuống thay vì mở ra xem
        }

        public Task<string> UploadFileAsync(IFormFile file, string prefix)
        {
            throw new NotImplementedException();
        }

        public Task<string> GeneratePresignedUploadUrlAsync(string fileName, string prefix, int expireMinutes = 6)
        {
            throw new NotImplementedException();
        }

        public Task<(byte[] FileData, string Contentype, string FileName)> ExportGamesExcelAsync(IEnumerable<GameResponseDto> games)
        {
            throw new NotImplementedException();
        }
    }
}

