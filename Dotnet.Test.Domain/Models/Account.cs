namespace Dotnet.Test.Domain.Models;

public class Account
{
    public int Id { get; set; }
    public required string AccountNumber { get; set; }
    public required string AccountHolderName { get; set; }
    public decimal Balance { get; set; }
    public string? AccountType { get; set; }
} 