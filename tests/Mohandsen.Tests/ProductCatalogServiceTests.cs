using Mohandsen.Models;
using Mohandsen.Services;
using Mohandsen.ViewModels.Products;
using Xunit;

namespace Mohandsen.Tests
{
    public class ProductCatalogServiceTests
    {
        [Fact]
        public async Task GetCatalogAsync_FiltersBySearchTerm()
        {
            using var context = TestDbContextFactory.Create();
            context.Products.AddRange(
                new Product { Name = "حديد تسليح", Price = 100 },
                new Product { Name = "أسمنت معبأ", Price = 50 });
            await context.SaveChangesAsync();

            var service = new ProductCatalogService(context, new NoOpFileUploadService());

            var result = await service.GetCatalogAsync("حديد", null);

            var product = Assert.Single(result.Products);
            Assert.Equal("حديد تسليح", product.Name);
        }

        [Fact]
        public async Task GetCatalogAsync_FiltersByCategory()
        {
            using var context = TestDbContextFactory.Create();
            var steel = new Category { Name = "حديد" };
            var cement = new Category { Name = "أسمنت" };
            context.Categories.AddRange(steel, cement);
            context.Products.AddRange(
                new Product { Name = "حديد تسليح", Price = 100, Category = steel },
                new Product { Name = "أسمنت معبأ", Price = 50, Category = cement });
            await context.SaveChangesAsync();

            var service = new ProductCatalogService(context, new NoOpFileUploadService());

            var result = await service.GetCatalogAsync(null, steel.Id);

            var product = Assert.Single(result.Products);
            Assert.Equal("حديد تسليح", product.Name);
        }

        [Fact]
        public async Task CreateAsync_ThenGetForEdit_RoundTripsFields()
        {
            using var context = TestDbContextFactory.Create();
            var service = new ProductCatalogService(context, new NoOpFileUploadService());

            var id = await service.CreateAsync(new ProductInput
            {
                Name = "خرسانة جاهزة",
                Price = 2200,
                Unit = "م³",
                Tags = "قواعد, أعمدة"
            });

            var edit = await service.GetForEditAsync(id);

            Assert.NotNull(edit);
            Assert.Equal("خرسانة جاهزة", edit!.Name);
            Assert.Equal(2200, edit.Price);
        }

        [Fact]
        public async Task DeleteAsync_RemovesProduct()
        {
            using var context = TestDbContextFactory.Create();
            var service = new ProductCatalogService(context, new NoOpFileUploadService());
            var id = await service.CreateAsync(new ProductInput { Name = "رمل", Price = 10 });

            var deleted = await service.DeleteAsync(id);

            Assert.True(deleted);
            Assert.Null(await service.GetForEditAsync(id));
        }
    }
}
