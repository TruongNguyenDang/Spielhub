using Spielhub.DTOs.Games;

namespace Spielhub.Services.Interfaces.Files
{
    public interface IFileService
    {
        // IFromFile la interface mac dinh cua cua .Net, dai dien cho file gui tu FE
        // Tra ve ten file duoc luu thanh cong (co doi ten file tranh trung lap)
        Task<string> UploadFileAsync(IFormFile file, string prefix);
        Task<string> GeneratePresignedUploadUrlAsync(string fileName, string prefix, int expireMinutes = 6);

        Task<(byte[] FileData, string ContentType)> DownloadFileAsync(string fileName);
        Task<(byte[] FileData, string Contentype, string FileName)> ExportGamesExcelAsync(IEnumerable<GameResponseDto> games);
    }
}

