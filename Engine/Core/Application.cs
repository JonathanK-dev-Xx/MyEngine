using Silk.NET.OpenGL;
using WorldScene = Engine.Scene.Scene;

namespace Engine.Core;

public abstract class Application : IDisposable
{
    protected Window Window { get; }
    protected WorldScene? ActiveScene { get; set; }

    protected Application(string title, int width = 1280, int height = 720)
    {
        Window = new Window(title, width, height);

        Window.Load += OnLoad;
        Window.Update += dt =>
        {
            Time.DeltaTime = (float)dt;
            Time.TotalTime += dt;
            ActiveScene?.Update((float)dt);
            OnUpdate((float)dt);
        };
        Window.Render += _ =>
        {
            Window.Gl.ClearColor(0.10f, 0.10f, 0.13f, 1f);
            Window.Gl.Clear(ClearBufferMask.ColorBufferBit);
            OnRender();
        };
    }

    protected virtual void OnLoad() => Logger.Info("Application loaded");
    protected virtual void OnUpdate(float deltaTime) { }
    protected virtual void OnRender() { }

    public void Run()
    {
        Logger.Info("Starting application");
        Window.Run();
    }

    public void Dispose() => Window.Dispose();
}