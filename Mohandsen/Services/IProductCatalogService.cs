using Mohandsen.ViewModels.Products;

namespace Mohandsen.Services
{
    public interface IProductCatalogService
    {
        Task<ProductCatalogViewModel> GetCatalogAsync(string? searchTerm, int? categoryId);
        Task<ProductDetailsViewModel?> GetDetailsAsync(int id);
        Task<IReadOnlyList<ProductListItemViewModel>> GetFeaturedAsync(int count);

        Task<IReadOnlyList<ProductListItemViewModel>> GetAllForAdminAsync();
        Task<ProductInput?> GetForEditAsync(int id);
        Task<int> CreateAsync(ProductInput input);
        Task<bool> UpdateAsync(ProductInput input);
        Task<bool> DeleteAsync(int id);
    }
}
