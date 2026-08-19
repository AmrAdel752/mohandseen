using Microsoft.EntityFrameworkCore;
using Mohandsen.Data;
using Mohandsen.Models;
using Mohandsen.ViewModels.Contact;

namespace Mohandsen.Services
{
    public class ContactService : IContactService
    {
        private readonly AppDbContext _context;

        public ContactService(AppDbContext context)
        {
            _context = context;
        }

        public async Task CreateAsync(ContactMessageInput input)
        {
            var message = new ContactMessage
            {
                Name = input.Name.Trim(),
                Email = input.Email.Trim(),
                Phone = string.IsNullOrWhiteSpace(input.Phone) ? null : input.Phone.Trim(),
                Subject = input.Subject.Trim(),
                Message = input.Message.Trim(),
                CreatedAt = DateTime.UtcNow
            };

            _context.ContactMessages.Add(message);
            await _context.SaveChangesAsync();
        }

        public async Task<IReadOnlyList<ContactMessageViewModel>> GetAllAsync()
        {
            return await _context.ContactMessages
                .OrderByDescending(message => message.CreatedAt)
                .Select(message => new ContactMessageViewModel
                {
                    Id = message.Id,
                    Name = message.Name,
                    Email = message.Email,
                    Phone = message.Phone,
                    Subject = message.Subject,
                    Message = message.Message,
                    CreatedAt = message.CreatedAt,
                    IsRead = message.IsRead
                })
                .ToListAsync();
        }

        public Task<int> GetUnreadCountAsync()
        {
            return _context.ContactMessages.CountAsync(message => !message.IsRead);
        }

        public async Task<bool> MarkReadAsync(int id)
        {
            var message = await _context.ContactMessages.FindAsync(id);
            if (message == null)
            {
                return false;
            }

            message.IsRead = true;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var message = await _context.ContactMessages.FindAsync(id);
            if (message == null)
            {
                return false;
            }

            _context.ContactMessages.Remove(message);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
