namespace Engine.Scene;

public sealed class GameObject(string name = "GameObject")
{
    public string Name { get; set; } = name;
    public bool Active { get; set; } = true;
    public Transform Transform { get; } = new();

    public void Update(float deltaTime)
    {
        if (!Active)
            return;

        // Später: alle aktiven Components aktualisieren
    }
}