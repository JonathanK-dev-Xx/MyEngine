namespace Engine.Core;

public static class Logger
{
    public static void Info(string msg)  => Write("INFO", msg, ConsoleColor.Gray);
    public static void Warn(string msg)  => Write("WARN", msg, ConsoleColor.Yellow);
    public static void Error(string msg) => Write("ERROR", msg, ConsoleColor.Red);

    private static void Write(string level, string msg, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] [{level}] {msg}");
        Console.ResetColor();
    }
}