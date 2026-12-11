using Engine.Core;

namespace Runtime;

internal sealed class SandboxApp() : Application("MyEngine Sandbox");

internal static class Program
{
    private static void Main()
    {
        using var app = new SandboxApp();
        app.Run();
    }
}