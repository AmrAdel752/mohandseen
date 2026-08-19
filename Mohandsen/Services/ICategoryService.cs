using Mohandsen.Models;
using Mohandsen.ViewModels.Categories;

namespace Mohandsen.Services
{
    public interface ICategoryService
    {
        Task<IReadOnlyList<Category>> GetAllAsync();
        Task<IReadOnlyList<CategoryListItemViewModel>> GetAllForAdminAsync();
        Task<CategoryInput?> GetForEditAsync(int id);
        Task<int> CreateAsync(CategoryInput input);
        Task<bool> UpdateAsync(CategoryInput input);
        Task<(bool Success, string? Error)> DeleteAsync(int id);
    }
}
