using Engine.Core;

using var app = new GameApp();
app.Run();

class GameApp : Application
{
    public GameApp() : base("MyEngine") { }

    protected override void OnUpdate(float dt)
    {
        // game logic goes here
    }
}