using Microsoft.AspNetCore.Http;
using Mohandsen.Services;

namespace Mohandsen.Tests
{
    /// <summary>Stub used by service tests that don't exercise image handling.</summary>
    internal class NoOpFileUploadService : IFileUploadService
    {
        public Task<string> SaveProductImageAsync(IFormFile file) => Task.FromResult("/img/products/stub.png");

        public void DeleteProductImage(string? imagePath)
        {
            // no-op
        }
    }
}
