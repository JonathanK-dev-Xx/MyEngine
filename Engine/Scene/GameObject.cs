using Engine.Components;

namespace Engine.Scene;

public sealed class GameObject(string name = "GameObject")
{
    private readonly List<Component> _components = [];

    public string Name { get; set; } = name;
    public bool Active { get; set; } = true;
    public Transform Transform { get; } = new();
    public IReadOnlyList<Component> Components => _components;

    public T AddComponent<T>() where T : Component, new()
    {
        var component = new T { GameObject = this };
        _components.Add(component);
        component.OnAttach();
        return component;
    }

    public T? GetComponent<T>() where T : Component
    {
        for (int i = 0; i < _components.Count; i++)
        {
            if (_components[i] is T typed)
                return typed;
        }
        return null;
    }

    public bool RemoveComponent<T>() where T : Component
    {
        var component = GetComponent<T>();
        if (component is null)
            return false;

        component.OnDetach();
        _components.Remove(component);
        return true;
    }

    public void Update(float deltaTime)
    {
        if (!Active)
            return;

        for (int i = 0; i < _components.Count; i++)
        {
            var component = _components[i];
            if (!component.Enabled)
                continue;

            if (!component.HasStarted)
            {
                component.Start();
                component.HasStarted = true;
            }

            component.Update(deltaTime);
        }
    }
}