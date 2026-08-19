using Mohandsen.ViewModels.Customers;

namespace Mohandsen.Services
{
    public interface ICustomerService
    {
        Task<IReadOnlyList<CustomerViewModel>> GetAllAsync();
        Task<CustomerViewModel?> GetDetailsAsync(int id);
        Task<CustomerInput?> GetEditInputAsync(int id);
        Task<int> CreateAsync(CustomerInput input);
        Task<bool> UpdateAsync(CustomerInput input);
        Task<bool> DeleteAsync(int id);
    }
}
