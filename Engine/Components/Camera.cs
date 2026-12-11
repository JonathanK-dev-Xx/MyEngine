using System.Numerics;

namespace Engine.Components;

public sealed class Camera : Component
{
    public float FieldOfViewDegrees { get; set; } = 60f;
    public float NearPlane { get; set; } = 0.1f;
    public float FarPlane { get; set; } = 1000f;

    public Vector3 Forward =>
        Vector3.Normalize(Vector3.Transform(-Vector3.UnitZ, Transform.Rotation));

    public Vector3 Up =>
        Vector3.Normalize(Vector3.Transform(Vector3.UnitY, Transform.Rotation));

    public Matrix4x4 GetViewMatrix()
    {
        Vector3 position = Transform.Position;
        return Matrix4x4.CreateLookAt(position, position + Forward, Up);
    }

    public Matrix4x4 GetProjectionMatrix(float aspectRatio)
    {
        float fovRadians = float.DegreesToRadians(FieldOfViewDegrees);
        float safeAspect = MathF.Max(aspectRatio, 0.0001f);
        return Matrix4x4.CreatePerspectiveFieldOfView(fovRadians, safeAspect, NearPlane, FarPlane);
    }
}