using Microsoft.EntityFrameworkCore;
using Mohandsen.Data;
using Mohandsen.Models;
using Mohandsen.ViewModels.Customers;

namespace Mohandsen.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly AppDbContext _context;

        public CustomerService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<CustomerViewModel>> GetAllAsync()
        {
            return await _context.Customers
                .OrderBy(customer => customer.cutomerName)
                .Select(customer => ToViewModel(customer))
                .ToListAsync();
        }

        public async Task<CustomerViewModel?> GetDetailsAsync(int id)
        {
            var customer = await _context.Customers.FirstOrDefaultAsync(customer => customer.cutomerid == id);
            return customer == null ? null : ToViewModel(customer);
        }

        public async Task<CustomerInput?> GetEditInputAsync(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
            {
                return null;
            }

            return new CustomerInput
            {
                Id = customer.cutomerid,
                Name = customer.cutomerName,
                Address = customer.cutomerAddress,
                Email = customer.Email,
                EmployeeId = customer.EmployeeId
            };
        }

        public async Task<int> CreateAsync(CustomerInput input)
        {
            var customer = new Customer
            {
                cutomerName = input.Name.Trim(),
                cutomerAddress = input.Address.Trim(),
                Email = input.Email.Trim(),
                EmployeeId = input.EmployeeId
            };

            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();
            return customer.cutomerid;
        }

        public async Task<bool> UpdateAsync(CustomerInput input)
        {
            var customer = await _context.Customers.FindAsync(input.Id);
            if (customer == null)
            {
                return false;
            }

            customer.cutomerName = input.Name.Trim();
            customer.cutomerAddress = input.Address.Trim();
            customer.Email = input.Email.Trim();
            customer.EmployeeId = input.EmployeeId;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
            {
                return false;
            }

            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();
            return true;
        }

        private static CustomerViewModel ToViewModel(Customer customer)
        {
            return new CustomerViewModel
            {
                Id = customer.cutomerid,
                Name = customer.cutomerName,
                Address = customer.cutomerAddress,
                Email = customer.Email,
                EmployeeId = customer.EmployeeId
            };
        }
    }
}
