using Lumi2D.Core.Exceptions;
using Lumi2D.Core.Resources;
using Silk.NET.OpenGL;

namespace Lumi2D.Core.Internal.OpenGL.Buffers;

internal struct VertexLayoutElement(bool normalized, VertexAttribPointerType type, int count)
{
    public bool Normalized = normalized;
    public VertexAttribPointerType Type = type;
    public int Count = count;
}

internal class VertexArray<T> : IDisposable where T : unmanaged
{
    private VertexLayoutElement[] _elements;
    private uint _id;

    GraphicsDevice _graphicsDevice;
    
    public unsafe VertexArray(GraphicsDevice graphicsDevice, VertexLayoutElement[] elements, VertexBuffer<T> buffer, IndexBuffer indexBuffer)
    {
        _graphicsDevice = graphicsDevice;
        _elements = elements;
        _id = _graphicsDevice.OpenGL.GenVertexArray();
        Bind();
        buffer.Bind();
        indexBuffer.Bind();

        uint stride = (uint)sizeof(T);

        int offset = 0;
        for (uint i = 0; i < elements.Length; i++)
        {
            var element = elements[i];
            _graphicsDevice.OpenGL.VertexAttribPointer(i, element.Count, element.Type, element.Normalized, stride, (void*)offset);
            _graphicsDevice.OpenGL.EnableVertexAttribArray(i);
            offset += GetByteSize(element.Type) * element.Count;
        }
        
        Unbind();
        buffer.Unbind();
        indexBuffer.Unbind();
    }
    
    private static int GetByteSize(VertexAttribPointerType type) => type switch
    {
        VertexAttribPointerType.Byte  => sizeof(sbyte),
        VertexAttribPointerType.UnsignedByte => sizeof(byte),
        VertexAttribPointerType.Short => sizeof(short),
        VertexAttribPointerType.UnsignedShort => sizeof(ushort),
        VertexAttribPointerType.Int => sizeof(int),
        VertexAttribPointerType.UnsignedInt => sizeof(uint),
        VertexAttribPointerType.Float => sizeof(float),
        VertexAttribPointerType.Double => sizeof(double),
        VertexAttribPointerType.HalfFloat => 2,
        _ => throw new ArgumentOutOfRangeException(nameof(type), $"Unsupported type: {type}")
    };

    public void Bind()
    {
        if (_id == 0) throw new InvalidObjectException(OpenGlObjectType.VertexArray);
        _graphicsDevice.OpenGL.BindVertexArray(_id);
    }

    public void Unbind()
    {
        _graphicsDevice.OpenGL.BindVertexArray(0);
    }
    
    public void Dispose()
    {
        if (_id == 0) throw new InvalidObjectException(OpenGlObjectType.VertexBuffer);
        _graphicsDevice.OpenGL.DeleteVertexArray(_id);
        GC.SuppressFinalize(this);
    }
}