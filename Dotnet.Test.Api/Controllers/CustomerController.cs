using Dotnet.Test.Domain.Models;
using Dotnet.Test.Domain.Services;
using Microsoft.AspNetCore.Mvc;

namespace Dotnet.Test.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class CustomerController(ICustomerService customerService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(Customer customer)
    {
        var newCustomer = await customerService.CreateCustomerAsync(customer);
        return CreatedAtAction(nameof(GetById), new { id = newCustomer.Id }, newCustomer);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var customer = await customerService.GetCustomerAsync(id);
        return customer == null ? NotFound() : Ok(customer);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var customers = await customerService.GetAllCustomersAsync();
        return Ok(customers);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Customer customer)
    {
        if (id != customer.Id)
        {
            return BadRequest();
        }

        var updatedCustomer = await customerService.UpdateCustomerAsync(customer);
        return updatedCustomer == null ? NotFound() : Ok(updatedCustomer);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await customerService.DeleteCustomerAsync(id);
        return success ? NoContent() : NotFound();
    }
} 