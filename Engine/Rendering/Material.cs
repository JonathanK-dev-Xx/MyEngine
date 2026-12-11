using System.Numerics;

namespace Engine.Rendering;

public sealed class Material
{
    public Shader Shader { get; set; } = null!;
    public Vector4 Color { get; set; } = Vector4.One;
    // Später erweiterbar um z. B.: public Texture? AlbedoTexture { get; set; }
}