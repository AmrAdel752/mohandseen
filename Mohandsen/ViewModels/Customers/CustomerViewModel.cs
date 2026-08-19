namespace Mohandsen.ViewModels.Customers
{
    public class CustomerViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int EmployeeId { get; set; }
    }
}
