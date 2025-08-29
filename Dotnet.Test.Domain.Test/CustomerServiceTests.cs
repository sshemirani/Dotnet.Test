using Dotnet.Test.Domain.Data;
using Dotnet.Test.Domain.Models;
using Dotnet.Test.Domain.Services;
using Microsoft.EntityFrameworkCore;

namespace Dotnet.Test.Domain.Test;

public class CustomerServiceTests : IDisposable
{
    private readonly CustomerDbContext _context;
    private readonly CustomerService _service;

    public CustomerServiceTests()
    {
        var options = new DbContextOptionsBuilder<CustomerDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        _context = new CustomerDbContext(options);
        _service = new CustomerService(_context);
    }

    [Fact]
    public async Task CreateCustomerAsync_ShouldAddCustomer()
    {
        // Arrange
        var customer = new Customer { Name = "John", Surname = "Doe" };

        // Act
        await _service.CreateCustomerAsync(customer);

        // Assert
        var result = await _context.Customers.FirstOrDefaultAsync(c => c.Name == "John");
        Assert.NotNull(result);
        Assert.Equal("Doe", result.Surname);
    }

    [Fact]
    public async Task GetCustomerAsync_ShouldReturnCustomer()
    {
        // Arrange
        var customer = new Customer { Name = "Jane", Surname = "Doe" };
        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.GetCustomerAsync(customer.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Jane", result.Name);
    }
    
    [Fact]
    public async Task GetAllCustomersAsync_ShouldReturnAllCustomers()
    {
        // Arrange
        _context.Customers.Add(new Customer { Name = "John", Surname = "Smith" });
        _context.Customers.Add(new Customer { Name = "Peter", Surname = "Jones" });
        await _context.SaveChangesAsync();
    
        // Act
        var result = await _service.GetAllCustomersAsync();
    
        // Assert
        Assert.Equal(2, result.Count);
    }
    
    [Fact]
    public async Task UpdateCustomerAsync_ShouldUpdateCustomer()
    {
        // Arrange
        var customer = new Customer { Name = "John", Surname = "Doe" };
        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();
    
        // Act
        customer.Name = "John Updated";
        var result = await _service.UpdateCustomerAsync(customer);
    
        // Assert
        Assert.NotNull(result);
        Assert.Equal("John Updated", result.Name);
    }
    
    [Fact]
    public async Task DeleteCustomerAsync_ShouldRemoveCustomer()
    {
        // Arrange
        var customer = new Customer { Name = "John", Surname = "Doe" };
        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();
    
        // Act
        var result = await _service.DeleteCustomerAsync(customer.Id);
    
        // Assert
        Assert.True(result);
        Assert.Null(await _context.Customers.FindAsync(customer.Id));
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
} 