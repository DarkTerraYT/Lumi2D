using System.Drawing;
using Lumi2D.Core.Math;
using Silk.NET.Maths;
using Silk.NET.OpenGL;
using StbImageSharp;

namespace Lumi2D.Core.Resources;

/// <summary>
/// Represents a texture.
/// </summary>
public class Texture2D
{
    private uint _id;
    private GraphicsDevice _graphicsDevice;

    internal uint TextureId => _id;

    /// <summary>
    /// The horizontal size of the texture in pixels
    /// </summary>
    public int Width { get; private set; }
    /// <summary>
    /// The vertical size of the texture in pixels
    /// </summary>
    public int Height { get; private set; }
    
    /// <summary>
    /// The size of the texture in pixels.
    /// </summary>
    public Vector2Int Size => new(Width, Height);
    
    private TextureUnit _textureUnit;
    
    /// <summary>
    /// Create a texture with the file data.
    /// </summary>
    /// <param name="graphicsDevice">The graphics device associated with the window.</param>
    /// <param name="data">The file data.</param>
    public Texture2D(GraphicsDevice graphicsDevice, byte[] data)
    {
        _textureUnit = TextureUnit.Texture0;
        _graphicsDevice = graphicsDevice;
        _id = _graphicsDevice.OpenGL.GenTexture();
        SetData(data);
    }

    /// <summary>
    /// Sets the texture to loaded information from a file such as a png. This does not work with raw RGBA color values.
    /// </summary>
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

    /// <summary>
    /// Load a texture from a file.
    /// </summary>
    /// <param name="graphicsDevice">The graphics device associated with your game window.</param>
    /// <param name="filename">The file location of your texture</param>
    public static Texture2D FromFile(GraphicsDevice graphicsDevice, string filename)
    {
        return new Texture2D(graphicsDevice, File.ReadAllBytes(filename));
    }
}