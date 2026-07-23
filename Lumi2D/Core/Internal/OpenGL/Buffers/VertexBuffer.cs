using Lumi2D.Core.Exceptions;
using Lumi2D.Core.Resources;
using Silk.NET.OpenGL;

namespace Lumi2D.Core.Internal.OpenGL.Buffers;

internal class VertexBuffer<T> : IDisposable where T : unmanaged
{
    private uint _id;

    private GraphicsDevice _graphicsDevice;
    
    public VertexBuffer(GraphicsDevice graphicsDevice, T[] data, bool dynamic)
    {
        _graphicsDevice = graphicsDevice;
        _id = graphicsDevice.OpenGL.GenBuffer();
        Dynamic = dynamic;
        SetData(data);
    }

    public unsafe void SetData(T[] data)
    {
        Bind();
        
        fixed (T* buf = data)
        {
            _graphicsDevice.OpenGL.BufferData(BufferTargetARB.ArrayBuffer, (nuint) (data.Length * sizeof(T)), buf, Dynamic ? BufferUsageARB.DynamicDraw : BufferUsageARB.StaticDraw);
        }
        
        _vertexCount = (uint)data.Length;
        
        Unbind();
    }
    
    public void Dispose()
    {
        if (_id == 0) throw new InvalidObjectException(OpenGlObjectType.VertexBuffer);
        _graphicsDevice.OpenGL.DeleteBuffer(_id);
        GC.SuppressFinalize(this);
    }

    public void Bind()
    {
        if (_id == 0) throw new InvalidObjectException(OpenGlObjectType.VertexBuffer);
        _graphicsDevice.OpenGL.BindBuffer(BufferTargetARB.ArrayBuffer, _id);
    }

    public void Unbind()
    {
        _graphicsDevice.OpenGL.BindBuffer(BufferTargetARB.ArrayBuffer, 0);
    }
    
    public uint VertexCount => _vertexCount;
    private uint _vertexCount;

    public readonly bool Dynamic;
}