using Mohandsen.ViewModels.Contact;

namespace Mohandsen.Services
{
    public interface IContactService
    {
        Task CreateAsync(ContactMessageInput input);
        Task<IReadOnlyList<ContactMessageViewModel>> GetAllAsync();
        Task<int> GetUnreadCountAsync();
        Task<bool> MarkReadAsync(int id);
        Task<bool> DeleteAsync(int id);
    }
}
