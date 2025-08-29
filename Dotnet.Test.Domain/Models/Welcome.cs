namespace Dotnet.Test.Domain.Models;

public class Welcome(string name)
{
    public string Name { get; set; } = "Welcome " + name + "!";
}