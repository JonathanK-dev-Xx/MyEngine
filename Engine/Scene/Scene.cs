namespace Engine.Scene;

public sealed class Scene(string name = "UntitledScene")
{
    private readonly List<GameObject> _gameObjects = [];

    public string Name { get; set; } = name;
    public IReadOnlyList<GameObject> GameObjects => _gameObjects;

    public GameObject CreateGameObject(string name = "GameObject")
    {
        var obj = new GameObject(name);
        _gameObjects.Add(obj);
        return obj;
    }

    public void Add(GameObject gameObject)
    {
        ArgumentNullException.ThrowIfNull(gameObject);
        if (!_gameObjects.Contains(gameObject))
            _gameObjects.Add(gameObject);
    }

    public void Remove(GameObject gameObject)
    {
        _gameObjects.Remove(gameObject);
    }

    public void Update(float deltaTime)
    {
        for (int i = 0; i < _gameObjects.Count; i++)
        {
            _gameObjects[i].Update(deltaTime);
        }
    }
}