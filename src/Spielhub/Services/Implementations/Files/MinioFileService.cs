using System.Net;
using Amazon.S3;
using Amazon.S3.Model;
using Amazon.S3.Transfer;
using Microsoft.Extensions.Options;
using Spielhub.DTOs.Games;
using Spielhub.Options;
using Spielhub.Services.Interfaces.Files;

namespace Spielhub.Services.Implementations.Files
{
    public class MinioFileService : IFileService
    {
        private readonly AmazonS3Client _s3Client;
        private readonly string _bucketName;
        public MinioFileService(IOptions<MinioOptions> options)
        {
            var minioConfig = options.Value;
            _bucketName = minioConfig.BucketName;
            var s3Config  = new AmazonS3Config
            {
                ServiceURL =  $"http://{minioConfig.Endpoint}",
                ForcePathStyle = true
            };
            _s3Client = new AmazonS3Client(minioConfig.AccessKey, minioConfig.SecretKey, s3Config);
            EnsureBucketExistsAsync().Wait();
        }
        private async Task EnsureBucketExistsAsync()
        {
            var bucketExists = await Amazon.S3.Util.AmazonS3Util.DoesS3BucketExistV2Async(_s3Client, _bucketName);
            if (!bucketExists)
            {
                await _s3Client.PutBucketAsync(new PutBucketRequest{ BucketName = _bucketName, UseClientRegion = true});
            }
        }

        public async Task<string> UploadFileAsync(IFormFile file, string prefix)
        {
            if(file == null || file.Length == 0) throw new ArgumentException("File is empty.");
            var extension = Path.GetExtension(file.FileName);
            var newFileName = $"{prefix}{Guid.NewGuid()}{extension}";

            using var newMemoryStream = new MemoryStream();
            await file.CopyToAsync(newMemoryStream); // copy tu file vao RAM (memoryStream)
            newMemoryStream.Position = 0; // khi CopyToAsync chay xong, con tro doc/ghi cua stream dang o cuoi file
            // set lai con tro ve vi tri dau tien de S3 doc lai tu dau

            // Tao doi tuong upload request de upload len minio/s3
            var uploadRequest = new TransferUtilityUploadRequest
            {
                InputStream = newMemoryStream,
                Key = newFileName,
                BucketName = _bucketName,
                ContentType = file.ContentType
            };

            var fileTransferUtility = new TransferUtility(_s3Client);
            await fileTransferUtility.UploadAsync(uploadRequest);
            
            return newFileName;
        }

        public Task<string> GeneratePresignedUploadUrlAsync(string fileName, string prefix, int expireMinutes = 6)
        {
            var objectKey = $"{prefix}/{Guid.NewGuid()}_{fileName}";
            var request = new GetPreSignedUrlRequest()
            {
                BucketName = _bucketName,
                Key = objectKey,
                Verb = HttpVerb.PUT, // dung put khi FE upload
                Expires = DateTime.UtcNow.AddMinutes(expireMinutes)
            };
            var url = _s3Client.GetPreSignedURL(request);
            return Task.FromResult(url);
        }

        public async Task<(byte[] FileData, string ContentType)> DownloadFileAsync(string fileName)
        {
            try
            {
                var request = new GetObjectRequest {BucketName = _bucketName, Key = fileName};
                // su dung using var vi lien quan den Garbage Collector
                /*
                Cac tai nguyen lien quan den mang (NetworkStream), database connection, o cung (File Stream) la cac tai nguyen ko dc quan ly --> GC ko bt tu dong dong luong lai
                khi ham chay den dau ngoac ngon hoac ket thuc. tinh nang nay se tu dong goi ham .Dispose() de cat dut ketnoi mang de giai phong RAM ngay lap tuc.
                Neu ko co using thi gap nguy co ro ri Ram
                */
                using var response = await _s3Client.GetObjectAsync(request);
                using var responsStream = response.ResponseStream;
                using var memoryStream = new MemoryStream();

                await responsStream.CopyToAsync(memoryStream);
                return (memoryStream.ToArray(), response.Headers.ContentType);
            }catch(AmazonS3Exception ex) when (ex.StatusCode == HttpStatusCode.NotFound)
            {
                throw new FileNotFoundException("File not found on Minio server");
            }
        }

        public Task<(byte[] FileData, string Contentype, string FileName)> ExportGamesExcelAsync(IEnumerable<GameResponseDto> games)
        {
            throw new NotImplementedException();
        }
    }
}

