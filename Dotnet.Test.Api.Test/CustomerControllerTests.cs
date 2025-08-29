using System.Collections.Generic;
using System.Threading.Tasks;
using Dotnet.Test.Api.Controllers;
using Dotnet.Test.Domain.Models;
using Dotnet.Test.Domain.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace Dotnet.Test.Api.Test;

public class CustomerControllerTests
{
    private readonly Mock<ICustomerService> _mockService;
    private readonly CustomerController _controller;

    public CustomerControllerTests()
    {
        _mockService = new Mock<ICustomerService>(); 
        _controller = new CustomerController(_mockService.Object);
    }

    [Fact]
    public async Task Create_ReturnsCreatedAtAction()
    {
        // Arrange
        var customer = new Customer { Id = 1, Name = "Test", Surname = "User" };
        _mockService.Setup(s => s.CreateCustomerAsync(customer)).ReturnsAsync(customer);

        // Act
        var result = await _controller.Create(customer);

        // Assert
        var actionResult = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(nameof(CustomerController.GetById), actionResult.ActionName);
        Assert.Equal(customer.Id, actionResult.RouteValues["id"]);
        Assert.Equal(customer, actionResult.Value);
    }

    [Fact]
    public async Task GetById_ReturnsOkResult_WhenCustomerExists()
    {
        // Arrange
        var customer = new Customer { Id = 1, Name = "Test", Surname = "User" };
        _mockService.Setup(s => s.GetCustomerAsync(1)).ReturnsAsync(customer);

        // Act
        var result = await _controller.GetById(1);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(customer, okResult.Value);
    }

    [Fact]
    public async Task GetById_ReturnsNotFound_WhenCustomerDoesNotExist()
    {
        // Arrange
        _mockService.Setup(s => s.GetCustomerAsync(1)).ReturnsAsync((Customer)null);

        // Act
        var result = await _controller.GetById(1);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task GetAll_ReturnsOkResultWithListOfCustomers()
    {
        // Arrange
        var customers = new List<Customer>
        {
            new Customer { Id = 1, Name = "Test1", Surname = "User1" },
            new Customer { Id = 2, Name = "Test2", Surname = "User2" }
        };
        _mockService.Setup(s => s.GetAllCustomersAsync()).ReturnsAsync(customers);

        // Act
        var result = await _controller.GetAll();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(customers, okResult.Value);
    }

    [Fact]
    public async Task Update_ReturnsOkResult_WhenSuccessful()
    {
        // Arrange
        var customer = new Customer { Id = 1, Name = "Updated", Surname = "User" };
        _mockService.Setup(s => s.UpdateCustomerAsync(customer)).ReturnsAsync(customer);

        // Act
        var result = await _controller.Update(1, customer);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(customer, okResult.Value);
    }
    
    [Fact]
    public async Task Update_ReturnsBadRequest_WhenIdMismatch()
    {
        // Arrange
        var customer = new Customer { Id = 2, Name = "Test", Surname = "User" };

        // Act
        var result = await _controller.Update(1, customer);

        // Assert
        Assert.IsType<BadRequestResult>(result);
    }

    [Fact]
    public async Task Delete_ReturnsNoContent_WhenSuccessful()
    {
        // Arrange
        _mockService.Setup(s => s.DeleteCustomerAsync(1)).ReturnsAsync(true);

        // Act
        var result = await _controller.Delete(1);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task Delete_ReturnsNotFound_WhenCustomerDoesNotExist()
    {
        // Arrange
        _mockService.Setup(s => s.DeleteCustomerAsync(1)).ReturnsAsync(false);

        // Act
        var result = await _controller.Delete(1);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }
} 