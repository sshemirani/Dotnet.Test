using Dotnet.Test.Domain.Data;
using Dotnet.Test.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Dotnet.Test.Domain.Services;

public class CustomerService(CustomerDbContext context) : ICustomerService
{
    public virtual async Task<Customer> CreateCustomerAsync(Customer customer)
    {
        context.Customers.Add(customer);
        await context.SaveChangesAsync();
        return customer;
    }

    public virtual async Task<Customer?> GetCustomerAsync(int id)
    {
        return await context.Customers.FindAsync(id);
    }

    public virtual async Task<List<Customer>> GetAllCustomersAsync()
    {
        return await context.Customers.ToListAsync();
    }

    public virtual async Task<Customer?> UpdateCustomerAsync(Customer customer)
    {
        var existingCustomer = await context.Customers.FindAsync(customer.Id);
        if (existingCustomer == null)
        {
            return null;
        }

        existingCustomer.Name = customer.Name;
        existingCustomer.Surname = customer.Surname;

        await context.SaveChangesAsync();
        return existingCustomer;
    }

    public virtual async Task<bool> DeleteCustomerAsync(int id)
    {
        var customer = await context.Customers.FindAsync(id);
        if (customer == null)
        {
            return false;
        }

        context.Customers.Remove(customer);
        await context.SaveChangesAsync();
        return true;
    }
} 