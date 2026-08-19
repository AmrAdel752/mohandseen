namespace Mohandsen.ViewModels.Products
{
    public class ProductCatalogViewModel
    {
        public IReadOnlyList<ProductListItemViewModel> Products { get; set; } = Array.Empty<ProductListItemViewModel>();
        public IReadOnlyList<Mohandsen.Models.Category> Categories { get; set; } = Array.Empty<Mohandsen.Models.Category>();
        public string? SearchTerm { get; set; }
        public int? SelectedCategoryId { get; set; }
        public int TotalCount { get; set; }
    }
}
