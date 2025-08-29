using Dotnet.Test.Domain.Models;

namespace Dotnet.Test.Domain.Services;

public interface ICustomerService
{
    Task<Customer> CreateCustomerAsync(Customer customer);
    Task<Customer?> GetCustomerAsync(int id);
    Task<List<Customer>> GetAllCustomersAsync();
    Task<Customer?> UpdateCustomerAsync(Customer customer);
    Task<bool> DeleteCustomerAsync(int id);
} 