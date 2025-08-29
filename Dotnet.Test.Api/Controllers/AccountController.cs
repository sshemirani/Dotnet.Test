using Dotnet.Test.Domain.Models;
using Dotnet.Test.Domain.Services;
using Microsoft.AspNetCore.Mvc;

namespace Dotnet.Test.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class AccountController(IAccountService accountService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(Account account)
    {
        var newAccount = await accountService.CreateAccountAsync(account);
        return CreatedAtAction(nameof(GetById), new { id = newAccount.Id }, newAccount);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var account = await accountService.GetAccountAsync(id);
        return account == null ? NotFound() : Ok(account);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var accounts = await accountService.GetAllAccountsAsync();
        return Ok(accounts);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Account account)
    {
        if (id != account.Id)
        {
            return BadRequest();
        }

        var updatedAccount = await accountService.UpdateAccountAsync(account);
        return updatedAccount == null ? NotFound() : Ok(updatedAccount);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await accountService.DeleteAccountAsync(id);
        return success ? NoContent() : NotFound();
    }
} 