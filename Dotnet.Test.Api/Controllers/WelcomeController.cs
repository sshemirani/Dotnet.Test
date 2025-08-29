using Dotnet.Test.Domain.Models;
using Dotnet.Test.Domain.Services;
using Microsoft.AspNetCore.Mvc;

namespace Dotnet.Test.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class WelcomeController(WelcomeService welcomeService) : ControllerBase
{
    private readonly WelcomeService _welcomeService = welcomeService;

    [HttpGet]
    public IActionResult Index()
    {
        return Ok(_welcomeService.GetWelcomeMessage(new Welcome("Sam")));
    }
}