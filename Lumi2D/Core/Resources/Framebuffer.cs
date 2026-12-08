using Lumi2D.Core.Internal.OpenGL;
using Lumi2D.Core.Math;
using Silk.NET.OpenGL;

namespace Lumi2D.Core.Resources;

/// <summary>
/// A render texture works as a framebuffer. Use <see cref="Bind"/> to render to a render texture.
/// </summary>
public class Framebuffer : IDisposable
{
    private uint _textureId;
    private uint _depthTextureId;
    private uint _framebufferId;

    private int _textureUnit;
    
    private GraphicsDevice _graphicsDevice;

    /// <summary>
    /// Whether to use the window's framebuffer size as the RenderTexture size. Changing this will forcefully clear the texture to black. Note: setting this unbinds any currently active texture in slots 0 and 1
    /// </summary>
    public bool AssumeScreenSize
    {
        get; 
        set
        {
            if (value != field)
            {
                field = value;
                ResizeBuffers();
            }
            field = value;
        }
    }

    /// <summary>
    /// The size of the render texture. If <see cref="AssumeScreenSize"/> is true, then this is just the size of the window's framebuffer. Changing this value will set <see cref="AssumeScreenSize"/> to false. Note: setting this unbinds any currently active texture in slots 0 and 1
    /// </summary>
    public Vector2Int Size
    {
        get => AssumeScreenSize ? _graphicsDevice.FramebufferSize : field;
        set
        {
            if (AssumeScreenSize)
            {
                AssumeScreenSize = false;
            }
            else
            {
                ResizeBuffers();
            }
            field = value;
        }
    }

    /// <summary>
    /// Called when <see cref="Size"/> is changed. If the size is the same then this is not changed.
    /// </summary>
    public event Action<Vector2Int>? Resized;

    private bool _dirty;

    /// <summary>
    /// Creates a RenderTexture with the provided size.
    /// </summary>
    public Framebuffer(GraphicsDevice graphicsDevice, Vector2Int size)
    {
        Size = size;
        _graphicsDevice = graphicsDevice;
        
        _graphicsDevice.WindowFramebufferResized += FramebufferResized;
    }
    /// <summary>
    /// Creates a RenderTexture with the provided size.
    /// </summary>
    public Framebuffer(GraphicsDevice graphicsDevice, int width, int height)
    {
        Size = new Vector2Int(width, height);
        _graphicsDevice = graphicsDevice;
        
        _graphicsDevice.WindowFramebufferResized += FramebufferResized;
    }

    /// <summary>
    /// Creates a RenderTexture with the size of the window's framebuffer.
    /// </summary>
    public Framebuffer(GraphicsDevice graphicsDevice)
    {
        AssumeScreenSize = true;
        Size = Vector2Int.Zero;
        _graphicsDevice = graphicsDevice;

        _textureId = graphicsDevice.OpenGL.GenTexture();
        _depthTextureId = graphicsDevice.OpenGL.GenTexture();
        _framebufferId = graphicsDevice.OpenGL.GenFramebuffer();
        
        _graphicsDevice.WindowFramebufferResized += FramebufferResized;
    }
    
    /// <summary>
    /// 
    /// </summary>
    public void Bind()
    {
        _graphicsDevice.ActiveFramebuffer = this;
        _graphicsDevice.OpenGL.BindFramebuffer(FramebufferTarget.Framebuffer, _framebufferId);
    }

    private void ResizeBuffers()
    {
        BindTextures();
        _graphicsDevice.OpenGL.ActiveTexture(TextureUnit.Texture0);
        _graphicsDevice.OpenGL.TexImage2D(TextureTarget.Texture2D, 0, InternalFormat.Rgba, (uint)Size.X, (uint)Size.Y, 0, PixelFormat.Rgba, PixelType.UnsignedByte, in IntPtr.Zero);
        _graphicsDevice.OpenGL.ActiveTexture(TextureUnit.Texture1);
        _graphicsDevice.OpenGL.TexImage2D(TextureTarget.Texture2D, 0, InternalFormat.Depth24Stencil8, (uint)Size.X, (uint)Size.Y, 0, PixelFormat.DepthStencil, PixelType.UnsignedByte, in IntPtr.Zero);
        UnbindTextures();
    }

    public void BindTextures()
    {
        _graphicsDevice.OpenGL.ActiveTexture(TextureUnit.Texture0);
        _graphicsDevice.OpenGL.BindTexture(TextureTarget.Texture2D, _textureId);
        _graphicsDevice.OpenGL.ActiveTexture(TextureUnit.Texture1);
        _graphicsDevice.OpenGL.BindTexture(TextureTarget.Texture2D, _depthTextureId);
    }
    public void UnbindTextures()
    {
        _graphicsDevice.OpenGL.ActiveTexture(TextureUnit.Texture0);
        _graphicsDevice.OpenGL.BindTexture(TextureTarget.Texture2D, _textureId);
        _graphicsDevice.OpenGL.ActiveTexture(TextureUnit.Texture1);
        _graphicsDevice.OpenGL.BindTexture(TextureTarget.Texture2D, _depthTextureId);
    }

    /// <summary>
    /// Unbinds the framebuffer and texture.
    /// </summary>
    public void Unbind()
    {
        _graphicsDevice.OpenGL.BindFramebuffer(FramebufferTarget.Framebuffer, 0);
        _graphicsDevice.OpenGL.BindTexture(TextureTarget.Texture2D, 0);
    }

    private void FramebufferResized(Vector2Int size)
    {
        if (AssumeScreenSize) _dirty = true;
    }
    
    public void Dispose()
    {
        _graphicsDevice.FramebufferResized -= FramebufferResized;
        _graphicsDevice.OpenGL.DeleteFramebuffer(_framebufferId);
        _graphicsDevice.OpenGL.DeleteTexture(_textureId);
        _graphicsDevice.OpenGL.DeleteTexture(_depthTextureId);
        
        _framebufferId = 0;
        _depthTextureId = 0;
        _textureId = 0;
    }
}