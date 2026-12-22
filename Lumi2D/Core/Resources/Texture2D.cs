using System.Drawing;
using System.Runtime.InteropServices;
using Lumi2D.Core.OpenGL;
using Lumi2D.Core.Math;
using Silk.NET.Maths;
using Silk.NET.OpenGL;
using StbImageSharp;

namespace Lumi2D.Core.Resources;

/// <summary>
/// Represents a texture.
/// </summary>
public class Texture2D : IDisposable
{
    private uint _id;
    private GraphicsDevice _graphicsDevice;

    /// <summary>
    /// Advanced: The OpenGL handle of the texture. Any state you change with this is yours to own.
    /// </summary>
    /// <remarks>This may be removed at anytime</remarks>
    public uint TextureId => _id;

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

    private bool _mirror = false;

    /// <summary>
    /// Create a texture with the file data. Always creates an RGBA texture.
    /// </summary>
    /// <param name="graphicsDevice">The graphics device associated with the window.</param>
    /// <param name="data">The file data.</param>
    public Texture2D(GraphicsDevice graphicsDevice, byte[] data)
    {
        _graphicsDevice = graphicsDevice;
        _id = _graphicsDevice.OpenGL.GenTexture();
        ImageResult result = ImageResult.FromMemory(data, ColorComponents.RedGreenBlueAlpha);
        Width = result.Width;
        Height = result.Height;
        SetData(result.Data);
    }
    /// <summary>
    /// Create a texture from a stream containing file data. Always creates an RGBA texture.
    /// </summary>
    /// <param name="graphicsDevice">The graphics device associated with the window.</param>
    /// <param name="data">The file data.</param>
    public Texture2D(GraphicsDevice graphicsDevice, Stream data)
    {
        _graphicsDevice = graphicsDevice;
        _id = _graphicsDevice.OpenGL.GenTexture();
        ImageResult result = ImageResult.FromStream(data, ColorComponents.RedGreenBlueAlpha);
        Width = result.Width;
        Height = result.Height;
        SetData(result.Data);
    }

    /// <summary>
    /// Create a texture with raw color data
    /// </summary>
    /// <param name="graphicsDevice">The graphics device associated with the window.</param>
    /// <param name="width">The texture width.</param>
    /// <param name="height">The texture height.</param>
    /// <param name="data">The raw color data.</param>
    /// <param name="gpuFormat">The format of the color data to be stored on the gpu</param>
    /// <param name="cpuFormat">The format of the color data as currently stored on the cpu</param>
    /// <param name="type">The data type used to store color data.</param>
    public Texture2D(GraphicsDevice graphicsDevice, int width, int height, ReadOnlySpan<byte> data,
        InternalFormat gpuFormat = InternalFormat.Rgba8, PixelFormat cpuFormat = PixelFormat.Rgba,
        PixelType type = PixelType.UnsignedByte)
    {
        _graphicsDevice = graphicsDevice;
        _id = _graphicsDevice.OpenGL.GenTexture();
        Width = width;
        Height = height;
        SetData(data, gpuFormat, cpuFormat, type);
    }
    
    /// <summary>
    /// Create a texture with raw color data
    /// </summary>
    /// <param name="graphicsDevice">The graphics device associated with the window.</param>
    /// <param name="width">The texture width.</param>
    /// <param name="height">The texture height.</param>
    /// <param name="data">The raw color data.</param>
    /// <param name="gpuFormat">The format of the color data to be stored on the gpu</param>
    /// <param name="cpuFormat">The format of the color data as currently stored on the cpu</param>
    /// <param name="type">The data type used to store color data.</param>
    public Texture2D(GraphicsDevice graphicsDevice, int width, int height, byte[] data, InternalFormat gpuFormat = InternalFormat.Rgba8, PixelFormat cpuFormat = PixelFormat.Rgba, PixelType type = PixelType.UnsignedByte) : this(graphicsDevice, width, height, data.AsSpan(), gpuFormat, cpuFormat, type)
    {
    }

    /// <summary>
    /// Creates a Lumi2D mirror of a texture2D from elsewhere.
    /// </summary>
    /// <param name="graphicsDevice">The graphics device associated with the window.</param>
    /// <param name="width">The texture height.</param>
    /// <param name="height">The raw rgba bytes.</param>
    /// <param name="source">The id of the texture to be mirrored</param>
    public Texture2D(GraphicsDevice graphicsDevice, int width, int height, uint source)
    {
        _graphicsDevice = graphicsDevice;
        _id = source;
        Width = width;
        Height = height;
        _mirror = true;
    }

    /// <summary>
    /// Sets the texture to the provided. Does not resize the texture.
    /// </summary>
    /// <param name="data">The raw color data.</param>
    /// <param name="gpuFormat">The format of the color data to be stored on the gpu</param>
    /// <param name="cpuFormat">The format of the color data as currently stored on the cpu</param>
    /// <param name="type">The data type used to store color data.</param>
    public unsafe void SetData(ReadOnlySpan<byte> data, InternalFormat gpuFormat = InternalFormat.Rgba8, PixelFormat cpuFormat = PixelFormat.Rgba, PixelType type = PixelType.UnsignedByte)
    {
        Bind();
        
        fixed (byte* ptr = data)
        {
            _graphicsDevice.OpenGL.TexImage2D(TextureTarget.Texture2D, 0, gpuFormat, (uint)Width, (uint)Height, 0, cpuFormat, type, ptr);
        }
        
        Unbind();
    }
    
    /// <summary>
    /// Sets the texture to the provided. Does not resize the texture.
    /// </summary>
    /// <param name="data">The raw color data.</param>
    /// <param name="gpuFormat">The format of the color data to be stored on the gpu</param>
    /// <param name="cpuFormat">The format of the color data as currently stored on the cpu</param>
    /// <param name="type">The data type used to store color data.</param>
    public void SetData(byte[] data, InternalFormat gpuFormat = InternalFormat.Rgba8, PixelFormat cpuFormat = PixelFormat.Rgba, PixelType type = PixelType.UnsignedByte)
    {
        SetData(data.AsSpan(), gpuFormat, cpuFormat, type);
    }

    private int _textureUnit = 0;
    
    /// <summary>
    /// Binds this texture to the provided texture unit
    /// </summary>
    public void Bind(int textureUnit = 0)
    {
        ValidationHelper.CheckValidTextureUnitElseThrow(_graphicsDevice.OpenGL, textureUnit);
        _textureUnit = textureUnit;
        _graphicsDevice.OpenGL.ActiveTexture(TextureUnit.Texture0 + _textureUnit);
        _graphicsDevice.OpenGL.BindTexture(TextureTarget.Texture2D, _id);
        Sampler.Apply(_graphicsDevice);
        _graphicsDevice.OpenGL.ActiveTexture(TextureUnit.Texture0);
    }

    /// <summary>
    /// Unbinds this texture from the previous texture unit
    /// </summary>
    public void Unbind()
    {
        _graphicsDevice.OpenGL.ActiveTexture(TextureUnit.Texture0 + _textureUnit);
        _graphicsDevice.OpenGL.BindTexture(TextureTarget.Texture2D, 0);
        _graphicsDevice.OpenGL.ActiveTexture(TextureUnit.Texture0);
    }

    /// <summary>
    /// Describes how this texture will be sampled.
    /// </summary>
    public Sampler Sampler = Sampler.Default;
    
    /// <summary>
    /// Load a texture from a file.
    /// </summary>
    /// <param name="graphicsDevice">The graphics device associated with your game window.</param>
    /// <param name="filename">The file location of your texture</param>
    public static Texture2D FromFile(GraphicsDevice graphicsDevice, string filename)
    {
        Texture2D tex = new Texture2D(graphicsDevice, File.ReadAllBytes(filename));
        return tex;
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        if (!_mirror) _graphicsDevice.OpenGL.DeleteTexture(_id);
    }
}