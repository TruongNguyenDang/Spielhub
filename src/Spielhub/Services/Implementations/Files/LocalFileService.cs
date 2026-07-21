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

