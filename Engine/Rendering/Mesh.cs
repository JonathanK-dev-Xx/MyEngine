using System.Numerics;
using Silk.NET.OpenGL;

namespace Engine.Rendering;

public sealed class Mesh : IDisposable
{
    private readonly GL _gl;
    private readonly uint _vao;
    private readonly uint _vbo;
    private readonly uint _ebo;
    private readonly uint _indexCount;
    private bool _disposed;

    public Mesh(GL gl, float[] vertices, uint[] indices)
    {
        _gl = gl;
        _indexCount = (uint)indices.Length;

        _vao = _gl.GenVertexArray();
        _vbo = _gl.GenBuffer();
        _ebo = _gl.GenBuffer();

        _gl.BindVertexArray(_vao);

        _gl.BindBuffer(BufferTargetARB.ArrayBuffer, _vbo);
        unsafe
        {
            fixed (float* vPtr = vertices)
            {
                _gl.BufferData(
                    BufferTargetARB.ArrayBuffer,
                    (nuint)(vertices.Length * sizeof(float)),
                    vPtr,
                    BufferUsageARB.StaticDraw);
            }
        }

        _gl.BindBuffer(BufferTargetARB.ElementArrayBuffer, _ebo);
        unsafe
        {
            fixed (uint* iPtr = indices)
            {
                _gl.BufferData(
                    BufferTargetARB.ElementArrayBuffer,
                    (nuint)(indices.Length * sizeof(uint)),
                    iPtr,
                    BufferUsageARB.StaticDraw);
            }
        }

        // Standard-Layout: 3 Floats Position (x, y, z) pro Vertex
        const uint positionLocation = 0;
        const uint stride = 3 * sizeof(float);
        _gl.EnableVertexAttribArray(positionLocation);
        unsafe
        {
            _gl.VertexAttribPointer(
                positionLocation,
                3,
                VertexAttribPointerType.Float,
                false,
                stride,
                (void*)0);
        }

        _gl.BindVertexArray(0);
    }

    public void Bind()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        _gl.BindVertexArray(_vao);
    }

    public void Draw()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        _gl.BindVertexArray(_vao);
        unsafe
        {
            _gl.DrawElements(
                PrimitiveType.Triangles,
                _indexCount,
                DrawElementsType.UnsignedInt,
                (void*)0);
        }
        _gl.BindVertexArray(0);
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _disposed = true;
        _gl.DeleteBuffer(_ebo);
        _gl.DeleteBuffer(_vbo);
        _gl.DeleteVertexArray(_vao);
    }
}