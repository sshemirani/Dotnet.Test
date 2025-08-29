using Dotnet.Test.Domain.Data;
using Dotnet.Test.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Dotnet.Test.Domain.Services;

public class AccountService(CustomerDbContext context) : IAccountService
{
    public virtual async Task<Account> CreateAccountAsync(Account account)
    {
        context.Accounts.Add(account);
        await context.SaveChangesAsync();
        return account;
    }

    public virtual async Task<Account?> GetAccountAsync(int id)
    {
        return await context.Accounts.FindAsync(id);
    }

    public virtual async Task<List<Account>> GetAllAccountsAsync()
    {
        return await context.Accounts.ToListAsync();
    }

    public virtual async Task<Account?> UpdateAccountAsync(Account account)
    {
        var existingAccount = await context.Accounts.FindAsync(account.Id);
        if (existingAccount == null)
        {
            return null;
        }

        existingAccount.AccountNumber = account.AccountNumber;
        existingAccount.AccountHolderName = account.AccountHolderName;
        existingAccount.Balance = account.Balance;
        existingAccount.AccountType = account.AccountType;

        await context.SaveChangesAsync();
        return existingAccount;
    }

    public virtual async Task<bool> DeleteAccountAsync(int id)
    {
        var account = await context.Accounts.FindAsync(id);
        if (account == null)
        {
            return false;
        }

        context.Accounts.Remove(account);
        await context.SaveChangesAsync();
        return true;
    }
} 