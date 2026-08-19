using Mohandsen.Models;
using Mohandsen.Services;
using Mohandsen.ViewModels.QuoteRequests;
using Xunit;

namespace Mohandsen.Tests
{
    public class QuoteRequestServiceTests
    {
        private static CreateQuoteRequestInput ValidInput() => new()
        {
            CustomerName = "أحمد علي",
            Address = "القاهرة",
            ContactPhone = "01012345678",
            Email = "ahmed@example.com",
            ProductName = "حديد تسليح",
            Quantity = 5,
            Unit = "طن"
        };

        [Fact]
        public async Task CreateAsync_SetsStatusPendingAndGeneratesRequestNumber()
        {
            using var context = TestDbContextFactory.Create();
            var service = new QuoteRequestService(context);

            var id = await service.CreateAsync(ValidInput(), customerUserId: null);

            var details = await service.GetDetailsAsync(id);
            Assert.NotNull(details);
            Assert.Equal(RequestStatus.Pending, details!.Status);
            Assert.StartsWith("QR-", details.RequestNumber);
        }

        [Fact]
        public async Task CreateAsync_StoresRequestedItem()
        {
            using var context = TestDbContextFactory.Create();
            var service = new QuoteRequestService(context);

            var id = await service.CreateAsync(ValidInput(), customerUserId: null);
            var details = await service.GetDetailsAsync(id);

            var item = Assert.Single(details!.Items);
            Assert.Equal("حديد تسليح", item.ProductName);
            Assert.Equal(5, item.Quantity);
        }

        [Fact]
        public async Task CreateAsync_AssociatesCustomerUserId_WhenProvided()
        {
            using var context = TestDbContextFactory.Create();
            var service = new QuoteRequestService(context);

            var id = await service.CreateAsync(ValidInput(), customerUserId: "user-123");

            var mine = await service.GetByUserAsync("user-123");
            Assert.Contains(mine, r => r.Id == id);

            var someoneElses = await service.GetByUserAsync("someone-else");
            Assert.DoesNotContain(someoneElses, r => r.Id == id);
        }

        [Fact]
        public async Task UpdateAsync_ChangesStatusAndNotes()
        {
            using var context = TestDbContextFactory.Create();
            var service = new QuoteRequestService(context);
            var id = await service.CreateAsync(ValidInput(), customerUserId: null);

            var editInput = await service.GetEditInputAsync(id);
            Assert.NotNull(editInput);
            editInput!.Status = RequestStatus.Quoted;
            editInput.Notes = "تم تجهيز عرض السعر";

            var updated = await service.UpdateAsync(editInput);

            Assert.True(updated);
            var details = await service.GetDetailsAsync(id);
            Assert.Equal(RequestStatus.Quoted, details!.Status);
            Assert.Equal("تم تجهيز عرض السعر", details.Notes);
        }

        [Fact]
        public async Task UpdateAsync_ReturnsFalse_WhenRequestDoesNotExist()
        {
            using var context = TestDbContextFactory.Create();
            var service = new QuoteRequestService(context);

            var updated = await service.UpdateAsync(new EditQuoteRequestInput { Id = 999, Status = RequestStatus.Cancelled });

            Assert.False(updated);
        }

        [Fact]
        public async Task DeleteAsync_RemovesRequest()
        {
            using var context = TestDbContextFactory.Create();
            var service = new QuoteRequestService(context);
            var id = await service.CreateAsync(ValidInput(), customerUserId: null);

            var deleted = await service.DeleteAsync(id);

            Assert.True(deleted);
            Assert.Null(await service.GetDetailsAsync(id));
        }

        [Fact]
        public async Task GetAllAsync_OrdersByRequestDateDescending()
        {
            using var context = TestDbContextFactory.Create();
            var service = new QuoteRequestService(context);

            var firstId = await service.CreateAsync(ValidInput(), customerUserId: null);
            var secondId = await service.CreateAsync(ValidInput(), customerUserId: null);

            // Force distinct, deterministic timestamps so ordering isn't at the mercy of clock resolution.
            var first = await context.PurchaesRequests.FindAsync(firstId);
            var second = await context.PurchaesRequests.FindAsync(secondId);
            first!.RequestDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            second!.RequestDate = new DateTime(2026, 1, 2, 0, 0, 0, DateTimeKind.Utc);
            await context.SaveChangesAsync();

            var all = await service.GetAllAsync();

            Assert.True(all.Count >= 2);
            Assert.Equal(secondId, all[0].Id);
            Assert.Equal(firstId, all[1].Id);
        }
    }
}
