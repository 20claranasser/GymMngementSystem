namespace GymMangmentSystem.Services.Interface
{
    public interface IAttatchmentService
    {
        Task<string?> UploadAsync(Stream fileStream, string fileName, string folderName, CancellationToken ct);
        bool Delete(string fileName , string folderName);
        (Stream Stream, string ContentType)? GetFile(string fileName, string folderName);
    }
}
