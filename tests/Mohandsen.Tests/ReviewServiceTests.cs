using Mohandsen.Models;
using Mohandsen.Services;
using Mohandsen.ViewModels.Reviews;
using Xunit;

namespace Mohandsen.Tests
{
    public class ReviewServiceTests
    {
        [Fact]
        public async Task CreateAsync_AddsReview_AndComputesAverage()
        {
            using var context = TestDbContextFactory.Create();
            var product = new Product { Name = "حديد تسليح", Price = 100 };
            context.Products.Add(product);
            await context.SaveChangesAsync();

            var service = new ReviewService(context);

            var (success1, error1) = await service.CreateAsync(
                new ReviewInput { ProductId = product.Id, Rating = 5, Comment = "ممتاز" }, "user-1", "أحمد");
            var (success2, _) = await service.CreateAsync(
                new ReviewInput { ProductId = product.Id, Rating = 3 }, "user-2", "محمد");

            Assert.True(success1);
            Assert.Null(error1);
            Assert.True(success2);

            var (average, count) = await service.GetRatingSummaryAsync(product.Id);
            Assert.Equal(2, count);
            Assert.Equal(4, average);
        }

        [Fact]
        public async Task CreateAsync_RejectsSecondReviewFromSameUser()
        {
            using var context = TestDbContextFactory.Create();
            var product = new Product { Name = "أسمنت معبأ", Price = 50 };
            context.Products.Add(product);
            await context.SaveChangesAsync();

            var service = new ReviewService(context);
            await service.CreateAsync(new ReviewInput { ProductId = product.Id, Rating = 4 }, "user-1", "سارة");

            var (success, error) = await service.CreateAsync(
                new ReviewInput { ProductId = product.Id, Rating = 2 }, "user-1", "سارة");

            Assert.False(success);
            Assert.NotNull(error);

            var reviews = await service.GetForProductAsync(product.Id);
            Assert.Single(reviews);
        }

        [Fact]
        public async Task DeleteAsync_RemovesReview()
        {
            using var context = TestDbContextFactory.Create();
            var product = new Product { Name = "رمل", Price = 10 };
            context.Products.Add(product);
            await context.SaveChangesAsync();

            var service = new ReviewService(context);
            await service.CreateAsync(new ReviewInput { ProductId = product.Id, Rating = 5 }, "user-1", "خالد");
            var review = Assert.Single(await service.GetAllForAdminAsync());

            var deleted = await service.DeleteAsync(review.Id);

            Assert.True(deleted);
            Assert.Empty(await service.GetAllForAdminAsync());
        }
    }
}
