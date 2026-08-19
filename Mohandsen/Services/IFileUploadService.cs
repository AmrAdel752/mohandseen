using Microsoft.AspNetCore.Http;

namespace Mohandsen.Services
{
    public interface IFileUploadService
    {
        /// <summary>Saves an uploaded image under wwwroot/img/products and returns its web-relative path.</summary>
        Task<string> SaveProductImageAsync(IFormFile file);

        void DeleteProductImage(string? imagePath);
    }
}
