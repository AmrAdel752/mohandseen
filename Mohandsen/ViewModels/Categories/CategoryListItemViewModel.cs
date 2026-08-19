namespace Mohandsen.ViewModels.Categories
{
    public class CategoryListItemViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? IconClass { get; set; }
        public int SortOrder { get; set; }
        public int ProductCount { get; set; }
    }
}
