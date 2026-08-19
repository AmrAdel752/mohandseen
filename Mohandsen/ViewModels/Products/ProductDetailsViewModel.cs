using Mohandsen.ViewModels.Reviews;

namespace Mohandsen.ViewModels.Products
{
    public class ProductDetailsViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string? Unit { get; set; }
        public string? Description { get; set; }
        public string? ImagePath { get; set; }
        public string? CategoryName { get; set; }
        public int? CategoryId { get; set; }
        public IReadOnlyList<string> Tags { get; set; } = Array.Empty<string>();
        public IReadOnlyList<ProductListItemViewModel> RelatedProducts { get; set; } = Array.Empty<ProductListItemViewModel>();

        public double AverageRating { get; set; }
        public int ReviewCount { get; set; }
        public IReadOnlyList<ReviewViewModel> Reviews { get; set; } = Array.Empty<ReviewViewModel>();
    }
}
