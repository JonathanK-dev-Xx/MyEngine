using Engine.Rendering;

namespace Engine.Components;

public sealed class MeshRenderer : Component
{
    public Mesh Mesh { get; set; } = null!;
    public Material Material { get; set; } = null!;
}