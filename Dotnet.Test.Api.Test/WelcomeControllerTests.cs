using Dotnet.Test.Api.Controllers;
using Dotnet.Test.Domain.Models;
using Dotnet.Test.Domain.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Dotnet.Test.Api.Test;

public class WelcomeControllerTests
{
    [Fact]
    public void Index_ReturnsOkObjectResult_WithWelcomeMessage()
    {
        // Arrange
        var welcomeServiceMock = new Mock<WelcomeService>();
        var welcomeMessage = new Welcome("Sam");
        welcomeServiceMock.Setup(service => service.GetWelcomeMessage(It.IsAny<Welcome>()))
            .Returns(welcomeMessage);

        var controller = new WelcomeController(welcomeServiceMock.Object);

        // Act
        var result = controller.Index();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var actualWelcome = Assert.IsType<Welcome>(okResult.Value);
        Assert.Equal(welcomeMessage.Name, actualWelcome.Name);
    }
}