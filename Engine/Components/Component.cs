using Engine.Scene;

namespace Engine.Components;

public abstract class Component
{
    public GameObject GameObject { get; internal set; } = null!;
    public Transform Transform => GameObject.Transform;
    public bool Enabled { get; set; } = true;

    internal bool HasStarted { get; set; }

    public virtual void OnAttach() { }
    public virtual void Start() { }
    public virtual void Update(float deltaTime) { }
    public virtual void OnDetach() { }
}