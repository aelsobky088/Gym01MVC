namespace Gym01.Services.Interfaces
{
    public interface IAttachmentService
    {
        Task<string?> UploadAsync(Stream fileStream, string fileName,string folderName, CancellationToken ct = default);
        bool Delete(string fileName,string folderName);
        (Stream FileStream, string ContentType)? GetFile(string fileName, string folderName);
    }
}
