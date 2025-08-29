using Dotnet.Test.Domain.Models;

namespace Dotnet.Test.Domain.Services;

public interface IAccountService
{
    Task<Account> CreateAccountAsync(Account account);
    Task<Account?> GetAccountAsync(int id);
    Task<List<Account>> GetAllAccountsAsync();
    Task<Account?> UpdateAccountAsync(Account account);
    Task<bool> DeleteAccountAsync(int id);
} 