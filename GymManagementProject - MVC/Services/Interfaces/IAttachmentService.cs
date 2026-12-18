namespace GymManagementProject___MVC.Services.Interfaces
{
    public interface IAttachmentService
    {
        Task<string?> UploadAsync(IFormFile file, string folderName, CancellationToken ct = default);
        Task<(byte[] Content, string ContentType)?> GetFileAsync(string fileName, string folderName, CancellationToken ct = default);
    }
}