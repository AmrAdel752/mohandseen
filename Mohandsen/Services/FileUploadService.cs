using Microsoft.AspNetCore.Http;

namespace Mohandsen.Services
{
    public class FileUploadValidationException : Exception
    {
        public FileUploadValidationException(string message) : base(message)
        {
        }
    }

    public class FileUploadService : IFileUploadService
    {
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp", ".gif" };
        private const long MaxFileSizeBytes = 3 * 1024 * 1024; // 3 MB
        private const string RelativeFolder = "img/products";

        private readonly IWebHostEnvironment _environment;

        public FileUploadService(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public async Task<string> SaveProductImageAsync(IFormFile file)
        {
            if (file.Length <= 0)
            {
                throw new FileUploadValidationException("الملف المرفوع فارغ.");
            }

            if (file.Length > MaxFileSizeBytes)
            {
                throw new FileUploadValidationException("حجم الصورة أكبر من 3 ميجابايت.");
            }

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(extension))
            {
                throw new FileUploadValidationException("امتداد الصورة غير مدعوم. استخدم jpg أو png أو webp أو gif.");
            }

            var folderPath = Path.Combine(_environment.WebRootPath, RelativeFolder);
            Directory.CreateDirectory(folderPath);

            var fileName = $"{Guid.NewGuid():N}{extension}";
            var fullPath = Path.Combine(folderPath, fileName);

            await using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return $"/{RelativeFolder}/{fileName}";
        }

        public void DeleteProductImage(string? imagePath)
        {
            if (string.IsNullOrWhiteSpace(imagePath))
            {
                return;
            }

            // Only ever delete files we manage under img/products; ignore seed/static assets.
            if (!imagePath.Replace('\\', '/').Contains($"/{RelativeFolder}/", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            var relative = imagePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
            var fullPath = Path.Combine(_environment.WebRootPath, relative);

            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }
        }
    }
}
