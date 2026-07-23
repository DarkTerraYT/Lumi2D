using System.Drawing;
using Lumi2D.Core.Math;
using Silk.NET.Maths;
using Silk.NET.OpenGL;
using StbImageSharp;

namespace Lumi2D.Core.Resources;

public class Texture2D
{
    private uint _id;
    private GraphicsDevice _graphicsDevice;

    internal uint TextureId => _id;

    public int Width { get; private set; }
    public int Height { get; private set; }
    
    public Vector2Int Size => new(Width, Height);
    
    private TextureUnit _textureUnit;
    
    public Texture2D(GraphicsDevice graphicsDevice, byte[] data)
    {
        _textureUnit = TextureUnit.Texture0;
        _graphicsDevice = graphicsDevice;
        _id = _graphicsDevice.OpenGL.GenTexture();
        SetData(data);
    }

    public unsafe void SetData(byte[] data)
    {
        Bind();
        ImageResult result = ImageResult.FromMemory(data, ColorComponents.RedGreenBlueAlpha);
        
        fixed (byte* ptr = result.Data)
        {
            _graphicsDevice.OpenGL.TexImage2D(TextureTarget.Texture2D, 0, InternalFormat.Rgba8, (uint)result.Width, (uint)result.Height, 0, PixelFormat.Rgba, PixelType.UnsignedByte, ptr);
        }
        
        Width = result.Width;
        Height = result.Height;
        Unbind();
    }
    
    internal void Bind()
    {
        _graphicsDevice.OpenGL.ActiveTexture(_textureUnit);
        _graphicsDevice.OpenGL.BindTexture(TextureTarget.Texture2D, _id);
    }

    internal void Unbind()
    {
        _graphicsDevice.OpenGL.ActiveTexture(_textureUnit);
        _graphicsDevice.OpenGL.BindTexture(TextureTarget.Texture2D, 0);
    }

    public static Texture2D FromFile(GraphicsDevice graphicsDevice, string filename)
    {
        return new Texture2D(graphicsDevice, File.ReadAllBytes(filename));
    }
}