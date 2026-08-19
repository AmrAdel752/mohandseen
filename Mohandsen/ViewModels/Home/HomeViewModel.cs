using Mohandsen.Models;
using Mohandsen.ViewModels.Products;

namespace Mohandsen.ViewModels.Home
{
    public class HomeViewModel
    {
        public IReadOnlyList<ProductListItemViewModel> FeaturedProducts { get; set; } = Array.Empty<ProductListItemViewModel>();
        public IReadOnlyList<Category> Categories { get; set; } = Array.Empty<Category>();
        public int TotalProducts { get; set; }
    }
}
