using Dotnet.Test.Domain.Models;

namespace Dotnet.Test.Domain.Services;

public class WelcomeService
{
    public virtual Welcome GetWelcomeMessage(Welcome welcome)
    {
        return welcome;
    }
}