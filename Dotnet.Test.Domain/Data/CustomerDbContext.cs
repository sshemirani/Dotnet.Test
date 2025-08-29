using Dotnet.Test.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Dotnet.Test.Domain.Data;

public class CustomerDbContext(DbContextOptions<CustomerDbContext> options) : DbContext(options)
{
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Account> Accounts { get; set; }
} 