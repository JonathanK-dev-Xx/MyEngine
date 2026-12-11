using System.Numerics;
using Engine.Components;
using Engine.Scene;
using Silk.NET.OpenGL;

namespace Engine.Rendering;

public sealed class Renderer(GL gl)
{
    private readonly GL _gl = gl;

    public Vector4 ClearColor { get; set; } = new(0.1f, 0.12f, 0.16f, 1.0f);

    public void BeginFrame(int viewportWidth, int viewportHeight)
    {
        int safeWidth = Math.Max(viewportWidth, 1);
        int safeHeight = Math.Max(viewportHeight, 1);

        _gl.Viewport(0, 0, (uint)safeWidth, (uint)safeHeight);
        _gl.ClearColor(ClearColor.X, ClearColor.Y, ClearColor.Z, ClearColor.W);
        _gl.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
        _gl.Enable(EnableCap.DepthTest);
    }

    public void RenderScene(Scene.Scene scene, Camera camera, int viewportWidth, int viewportHeight)
    {
        BeginFrame(viewportWidth, viewportHeight);

        float aspectRatio = viewportWidth / (float)Math.Max(viewportHeight, 1);
        Matrix4x4 view = camera.GetViewMatrix();
        Matrix4x4 projection = camera.GetProjectionMatrix(aspectRatio);

        foreach (var go in scene.GameObjects)
        {
            if (!go.Active)
                continue;

            var meshRenderer = go.GetComponent<MeshRenderer>();
            if (meshRenderer is null || !meshRenderer.Enabled)
                continue;

            if (meshRenderer.Mesh is null || meshRenderer.Material is null)
                continue;

            // Passe diesen Aufruf bei Bedarf an deine Methode in Transform.cs an
            Matrix4x4 model = go.Transform.GetLocalMatrix();

            var material = meshRenderer.Material;
            material.Shader.Use();
            material.Shader.SetUniform("uModel", model);
            material.Shader.SetUniform("uView", view);
            material.Shader.SetUniform("uProjection", projection);
            material.Shader.SetUniform("uColor", material.Color);

            meshRenderer.Mesh.Draw();
        }
    }
}