using Microsoft.EntityFrameworkCore;
using Mohandsen.Data;
using Mohandsen.Models;
using Mohandsen.ViewModels.Categories;

namespace Mohandsen.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly AppDbContext _context;

        public CategoryService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<Category>> GetAllAsync()
        {
            return await _context.Categories
                .OrderBy(category => category.SortOrder)
                .ThenBy(category => category.Name)
                .ToListAsync();
        }

        public async Task<IReadOnlyList<CategoryListItemViewModel>> GetAllForAdminAsync()
        {
            var categories = await _context.Categories
                .Include(category => category.Products)
                .OrderBy(category => category.SortOrder)
                .ThenBy(category => category.Name)
                .ToListAsync();

            return categories.Select(category => new CategoryListItemViewModel
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                IconClass = category.IconClass,
                SortOrder = category.SortOrder,
                ProductCount = category.Products.Count
            }).ToList();
        }

        public async Task<CategoryInput?> GetForEditAsync(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
            {
                return null;
            }

            return new CategoryInput
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                IconClass = category.IconClass,
                SortOrder = category.SortOrder
            };
        }

        public async Task<int> CreateAsync(CategoryInput input)
        {
            var category = new Category
            {
                Name = input.Name.Trim(),
                Description = input.Description?.Trim(),
                IconClass = input.IconClass?.Trim(),
                SortOrder = input.SortOrder
            };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
            return category.Id;
        }

        public async Task<bool> UpdateAsync(CategoryInput input)
        {
            var category = await _context.Categories.FindAsync(input.Id);
            if (category == null)
            {
                return false;
            }

            category.Name = input.Name.Trim();
            category.Description = input.Description?.Trim();
            category.IconClass = input.IconClass?.Trim();
            category.SortOrder = input.SortOrder;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<(bool Success, string? Error)> DeleteAsync(int id)
        {
            var category = await _context.Categories
                .Include(c => c.Products)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null)
            {
                return (false, "القسم غير موجود.");
            }

            if (category.Products.Any())
            {
                return (false, "لا يمكن حذف قسم يحتوي على منتجات. انقل المنتجات أولاً.");
            }

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
            return (true, null);
        }
    }
}
