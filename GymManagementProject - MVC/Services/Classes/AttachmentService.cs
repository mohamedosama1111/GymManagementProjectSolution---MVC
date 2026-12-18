using GymManagementProject___MVC.Services.Interfaces;

namespace GymManagementProject___MVC.Services.Classes
{
    public class AttachmentService : IAttachmentService
    {
        private readonly IWebHostEnvironment _webHostEnvironment;

        public AttachmentService(IWebHostEnvironment webHostEnvironment)
        {
            _webHostEnvironment = webHostEnvironment;
        }

        public async Task<string?> UploadAsync(IFormFile file, string folderName, CancellationToken ct = default)
        {
            //Validation => File exist
            if (file is null || file.Length == 0)
                return null;

            //Validation => Extension
            string[] allowedExtensions = [".jpg", ".jpeg", ".png"];
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(extension))
                return null;

            //Validation => Size
            const long maxFileSize = 5 * 1024 * 1024;
            if (file.Length > maxFileSize)
                return null;

            //Get Folder Path
            var folderPath = Path.Combine(_webHostEnvironment.ContentRootPath, folderName);

            //Ensure Folder Exist
            Directory.CreateDirectory(folderPath);

            //Generate File Name => GUID
            var storedFileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(folderPath, storedFileName);

            //Save File On Server
            await using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream, ct);

            return storedFileName;
        }

        public async Task<(byte[] Content, string ContentType)?> GetFileAsync(string fileName, string folderName, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return null;

            //Prevent Path Traversal
            var safeFileName = Path.GetFileName(fileName);
            var filePath = Path.Combine(_webHostEnvironment.ContentRootPath, folderName, safeFileName);

            if (!File.Exists(filePath))
                return null;

            var content = await File.ReadAllBytesAsync(filePath, ct);

            var extension = Path.GetExtension(safeFileName).ToLowerInvariant();
            var contentType = extension switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                _ => "application/octet-stream"
            };

            return (content, contentType);
        }
    }
}