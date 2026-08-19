using Mohandsen.Services;
using Mohandsen.ViewModels.Contact;
using Xunit;

namespace Mohandsen.Tests
{
    public class ContactServiceTests
    {
        [Fact]
        public async Task CreateAsync_StoresMessage_UnreadByDefault()
        {
            using var context = TestDbContextFactory.Create();
            var service = new ContactService(context);

            await service.CreateAsync(new ContactMessageInput
            {
                Name = "منى",
                Email = "mona@example.com",
                Subject = "استفسار عن الأسعار",
                Message = "محتاجة أعرف سعر الحديد بالطن."
            });

            var messages = await service.GetAllAsync();
            var message = Assert.Single(messages);
            Assert.False(message.IsRead);
            Assert.Equal(1, await service.GetUnreadCountAsync());
        }

        [Fact]
        public async Task MarkReadAsync_MarksMessageRead_AndUpdatesUnreadCount()
        {
            using var context = TestDbContextFactory.Create();
            var service = new ContactService(context);
            await service.CreateAsync(new ContactMessageInput
            {
                Name = "كريم",
                Email = "karim@example.com",
                Subject = "شكوى",
                Message = "الطلب اتأخر."
            });
            var message = Assert.Single(await service.GetAllAsync());

            var updated = await service.MarkReadAsync(message.Id);

            Assert.True(updated);
            Assert.Equal(0, await service.GetUnreadCountAsync());
        }

        [Fact]
        public async Task DeleteAsync_RemovesMessage()
        {
            using var context = TestDbContextFactory.Create();
            var service = new ContactService(context);
            await service.CreateAsync(new ContactMessageInput
            {
                Name = "ليلى",
                Email = "layla@example.com",
                Subject = "اقتراح",
                Message = "ياريت تضيفوا فلترة بالسعر."
            });
            var message = Assert.Single(await service.GetAllAsync());

            var deleted = await service.DeleteAsync(message.Id);

            Assert.True(deleted);
            Assert.Empty(await service.GetAllAsync());
        }
    }
}
