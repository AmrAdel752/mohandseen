using Mohandsen.Models;
using Mohandsen.Services;
using Mohandsen.ViewModels.Categories;
using Xunit;

namespace Mohandsen.Tests
{
    public class CategoryServiceTests
    {
        [Fact]
        public async Task DeleteAsync_Fails_WhenCategoryHasProducts()
        {
            using var context = TestDbContextFactory.Create();
            var category = new Category { Name = "حديد" };
            context.Categories.Add(category);
            context.Products.Add(new Product { Name = "حديد تسليح", Price = 100, Category = category });
            await context.SaveChangesAsync();

            var service = new CategoryService(context);

            var (success, error) = await service.DeleteAsync(category.Id);

            Assert.False(success);
            Assert.NotNull(error);
        }

        [Fact]
        public async Task DeleteAsync_Succeeds_WhenCategoryHasNoProducts()
        {
            using var context = TestDbContextFactory.Create();
            var category = new Category { Name = "قسم فارغ" };
            context.Categories.Add(category);
            await context.SaveChangesAsync();

            var service = new CategoryService(context);

            var (success, _) = await service.DeleteAsync(category.Id);

            Assert.True(success);
            Assert.Empty(await service.GetAllAsync());
        }

        [Fact]
        public async Task CreateAsync_AddsCategory()
        {
            using var context = TestDbContextFactory.Create();
            var service = new CategoryService(context);

            var id = await service.CreateAsync(new CategoryInput { Name = "بلاط", SortOrder = 3 });

            var all = await service.GetAllAsync();
            Assert.Contains(all, c => c.Id == id && c.Name == "بلاط");
        }
    }
}
