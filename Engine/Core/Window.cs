using Silk.NET.Maths;
using Silk.NET.OpenGL;
using Silk.NET.Windowing;

namespace Engine.Core;

public sealed class Window : IDisposable
{
    private readonly IWindow _window;

    public GL Gl { get; private set; } = null!;
    public int Width => _window.Size.X;
    public int Height => _window.Size.Y;

    public event Action? Load;
    public event Action<double>? Update;
    public event Action<double>? Render;

    public Window(string title, int width, int height)
    {
        var options = WindowOptions.Default with
        {
            Size = new Vector2D<int>(width, height),
            Title = title
        };

        _window = Silk.NET.Windowing.Window.Create(options);

        _window.Load += () =>
        {
            Gl = _window.CreateOpenGL();
            Gl.Viewport(0, 0, (uint)_window.FramebufferSize.X, (uint)_window.FramebufferSize.Y);
            Load?.Invoke();
        };
        _window.Update += dt => Update?.Invoke(dt);
        _window.Render += dt => Render?.Invoke(dt);
        _window.FramebufferResize += s => Gl?.Viewport(0, 0, (uint)s.X, (uint)s.Y);
    }

    public void Run() => _window.Run();
    public void Close() => _window.Close();
    public void Dispose() => _window.Dispose();
}