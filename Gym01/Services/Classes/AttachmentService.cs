using Gym01.Services.Interfaces;

namespace Gym01.Services.Classes
{
    public class AttachmentService : IAttachmentService
    {
        private const long MaxFileSize = 5 * 1024 * 1024; // 5 MB

        private static readonly string[] AllowedExtensions = [".jpg",".jpeg",".png"];

        private readonly ILogger<AttachmentService> _logger;
        private readonly IWebHostEnvironment _env;

        public AttachmentService(ILogger<AttachmentService> logger,
                                 IWebHostEnvironment env)
        {
            _logger = logger;
            _env = env;
        }
        public bool Delete(string fileName, string folderName)
        {
            if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folderName))
                return false;

            try
            {
                var filePath = Path.Combine(GetFolderPath(folderName), Path.GetFileName(fileName));
                if (!File.Exists(filePath))
                    return false;

                File.Delete(filePath);
                return true;
            }catch(Exception ex)
            {
                _logger.LogError(ex, $"Failed to Delete Attachment {fileName}");
                return false;
            }

        }

        public (Stream FileStream, string ContentType)? GetFile(string fileName, string folderName)
        {
            if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folderName))
                return null;

            var filePath = Path.Combine(GetFolderPath(folderName),Path.GetFileName(fileName)); // ../appsettings.json (make it safe)
            if (!File.Exists(filePath))
                return null;

            var contentType = Path.GetExtension(fileName).ToLower() switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                _ => "application/octet-stream"
            };

            var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
            return (fs, contentType);
        }

        public async Task<string?> UploadAsync(Stream fileStream, string fileName, string folderName, CancellationToken ct = default)
        {
            if (fileStream is null || !fileStream.CanRead || fileStream.Length == 0)
                return null;

            if (fileStream.Length > MaxFileSize)
            {
                _logger.LogWarning($"File size exceeds the maximum limit of ({fileStream.Length}) bytes.");
                return null;
            }

            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            if (string.IsNullOrEmpty(extension) || !AllowedExtensions.Contains(extension))
            {
                _logger.LogWarning($"File extension '{extension}' is not allowed.");
                return null;
            }

            var folderPath = GetFolderPath(folderName);
            Directory.CreateDirectory(folderPath); //if the folder doesn't exist, create it

            var storedFileName = $"{Guid.NewGuid()}{extension}"; //Guid to ensure unique file names 
            var filePath = Path.Combine(folderPath, storedFileName);

            try
            {
                await using var fs = new FileStream(filePath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
                await fileStream.CopyToAsync(fs, ct);
                return storedFileName;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed To Upload File {fileName}");
                return null;
            }
        }   

        private string GetFolderPath(string folderName)
        {
            return Path.Combine(_env.ContentRootPath, folderName);
        }
    }
}
