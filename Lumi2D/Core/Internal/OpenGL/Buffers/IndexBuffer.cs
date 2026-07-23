using Lumi2D.Core.Exceptions;
using Lumi2D.Core.Resources;
using Silk.NET.OpenGL;

namespace Lumi2D.Core.Internal.OpenGL.Buffers;

internal class IndexBuffer : IDisposable
{
    private uint _id;

    private GraphicsDevice _graphicsDevice;
    
    public IndexBuffer(GraphicsDevice graphicsDevice, uint[] data, bool dynamic)
    {
        _graphicsDevice = graphicsDevice;
        _id = _graphicsDevice.OpenGL.GenBuffer();
        Dynamic = dynamic;
        SetData(data);
    }

    public unsafe void SetData(uint[] data)
    {
        Bind();
        
        fixed (uint* buf = data)
        {
            _graphicsDevice.OpenGL.BufferData(BufferTargetARB.ElementArrayBuffer, (nuint) (data.Length * sizeof(uint)), buf, Dynamic ? BufferUsageARB.DynamicDraw : BufferUsageARB.StaticDraw);
        }
        
        _vertexCount = (uint)data.Length;
        
        Unbind();
    }
    
    public void Dispose()
    {
        if (_id == 0) throw new InvalidObjectException(OpenGlObjectType.IndexBuffer);
        _graphicsDevice.OpenGL.DeleteBuffer(_id);
        GC.SuppressFinalize(this);
    }

    public void Bind()
    {
        if (_id == 0) throw new InvalidObjectException(OpenGlObjectType.IndexBuffer);
        _graphicsDevice.OpenGL.BindBuffer(GLEnum.ElementArrayBuffer, _id);
    }

    public void Unbind()
    {
        _graphicsDevice.OpenGL.BindBuffer(GLEnum.ElementArrayBuffer, 0);
    }
    
    public uint VertexCount => _vertexCount;
    private uint _vertexCount;

    public readonly bool Dynamic;
}