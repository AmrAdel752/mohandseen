using Microsoft.EntityFrameworkCore;
using Mohandsen.Data;
using Mohandsen.Models;
using Mohandsen.ViewModels.Products;

namespace Mohandsen.Services
{
    public class ProductCatalogService : IProductCatalogService
    {
        private readonly AppDbContext _context;
        private readonly IFileUploadService _fileUploadService;

        public ProductCatalogService(AppDbContext context, IFileUploadService fileUploadService)
        {
            _context = context;
            _fileUploadService = fileUploadService;
        }

        public async Task<ProductCatalogViewModel> GetCatalogAsync(string? searchTerm, int? categoryId)
        {
            var query = _context.Products.Include(product => product.Category).AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.Trim();
                query = query.Where(product =>
                    EF.Functions.Like(product.Name, $"%{term}%") ||
                    (product.Description != null && EF.Functions.Like(product.Description, $"%{term}%")) ||
                    (product.Tags != null && EF.Functions.Like(product.Tags, $"%{term}%")));
            }

            if (categoryId.HasValue)
            {
                query = query.Where(product => product.CategoryId == categoryId);
            }

            var products = await query
                .OrderByDescending(product => product.IsFeatured)
                .ThenBy(product => product.Name)
                .ToListAsync();

            var categories = await _context.Categories
                .OrderBy(category => category.SortOrder)
                .ThenBy(category => category.Name)
                .ToListAsync();

            var ratings = await GetRatingsAsync(products.Select(p => p.Id));

            return new ProductCatalogViewModel
            {
                Products = products.Select(p => ToListItem(p, ratings)).ToList(),
                Categories = categories,
                SearchTerm = searchTerm,
                SelectedCategoryId = categoryId,
                TotalCount = products.Count
            };
        }

        public async Task<ProductDetailsViewModel?> GetDetailsAsync(int id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
            {
                return null;
            }

            var related = await _context.Products
                .Where(p => p.CategoryId == product.CategoryId && p.Id != product.Id)
                .OrderBy(p => p.Name)
                .Take(4)
                .ToListAsync();

            var ratings = await GetRatingsAsync(related.Select(p => p.Id).Append(product.Id));
            var (average, count) = ratings.TryGetValue(product.Id, out var summary) ? summary : (0, 0);

            return new ProductDetailsViewModel
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                Unit = product.Unit,
                Description = product.Description,
                ImagePath = product.ImagePath,
                CategoryName = product.Category?.Name,
                CategoryId = product.CategoryId,
                Tags = product.TagList.ToList(),
                RelatedProducts = related.Select(p => ToListItem(p, ratings)).ToList(),
                AverageRating = average,
                ReviewCount = count
            };
        }

        public async Task<IReadOnlyList<ProductListItemViewModel>> GetFeaturedAsync(int count)
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .OrderByDescending(p => p.IsFeatured)
                .ThenByDescending(p => p.CreatedAt)
                .Take(count)
                .ToListAsync();

            var ratings = await GetRatingsAsync(products.Select(p => p.Id));
            return products.Select(p => ToListItem(p, ratings)).ToList();
        }

        public async Task<IReadOnlyList<ProductListItemViewModel>> GetAllForAdminAsync()
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            var ratings = await GetRatingsAsync(products.Select(p => p.Id));
            return products.Select(p => ToListItem(p, ratings)).ToList();
        }

        public async Task<ProductInput?> GetForEditAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return null;
            }

            return new ProductInput
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                Unit = product.Unit,
                CategoryId = product.CategoryId,
                Description = product.Description,
                Tags = product.Tags,
                IsFeatured = product.IsFeatured,
                ExistingImagePath = product.ImagePath
            };
        }

        public async Task<int> CreateAsync(ProductInput input)
        {
            var product = new Product
            {
                Name = input.Name.Trim(),
                Price = input.Price,
                Unit = input.Unit?.Trim(),
                CategoryId = input.CategoryId,
                Description = input.Description?.Trim(),
                Tags = input.Tags?.Trim(),
                IsFeatured = input.IsFeatured,
                CreatedAt = DateTime.UtcNow
            };

            if (input.Image != null)
            {
                product.ImagePath = await _fileUploadService.SaveProductImageAsync(input.Image);
            }

            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return product.Id;
        }

        public async Task<bool> UpdateAsync(ProductInput input)
        {
            var product = await _context.Products.FindAsync(input.Id);
            if (product == null)
            {
                return false;
            }

            product.Name = input.Name.Trim();
            product.Price = input.Price;
            product.Unit = input.Unit?.Trim();
            product.CategoryId = input.CategoryId;
            product.Description = input.Description?.Trim();
            product.Tags = input.Tags?.Trim();
            product.IsFeatured = input.IsFeatured;

            if (input.Image != null)
            {
                var oldImage = product.ImagePath;
                product.ImagePath = await _fileUploadService.SaveProductImageAsync(input.Image);
                _fileUploadService.DeleteProductImage(oldImage);
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return false;
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            _fileUploadService.DeleteProductImage(product.ImagePath);
            return true;
        }

        private async Task<Dictionary<int, (double Average, int Count)>> GetRatingsAsync(IEnumerable<int> productIds)
        {
            var ids = productIds.Distinct().ToList();
            if (ids.Count == 0)
            {
                return new Dictionary<int, (double Average, int Count)>();
            }

            var grouped = await _context.Reviews
                .Where(review => ids.Contains(review.ProductId))
                .GroupBy(review => review.ProductId)
                .Select(group => new { ProductId = group.Key, Average = group.Average(r => r.Rating), Count = group.Count() })
                .ToListAsync();

            return grouped.ToDictionary(g => g.ProductId, g => (g.Average, g.Count));
        }

        private static ProductListItemViewModel ToListItem(Product product, IReadOnlyDictionary<int, (double Average, int Count)> ratings)
        {
            var (average, count) = ratings.TryGetValue(product.Id, out var summary) ? summary : (0, 0);
            return new ProductListItemViewModel
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                Unit = product.Unit,
                ImagePath = product.ImagePath,
                CategoryName = product.Category?.Name,
                CategoryId = product.CategoryId,
                Tags = product.TagList.ToList(),
                IsFeatured = product.IsFeatured,
                AverageRating = average,
                ReviewCount = count
            };
        }
    }
}
