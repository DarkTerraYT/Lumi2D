using Lumi2D.Core.OpenGL;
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

    public Texture2D ColorAttachment { get; }
    public Texture2D DepthAttachment { get; }

    /// <summary>
    /// The OpenGL handle of the framebuffer.
    /// </summary>
    /// <remarks>This may be removed at anytime</remarks>
    public uint NativeHandle => _framebufferId;

    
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

    /// <summary>
    /// Creates a RenderTexture with the provided size.
    /// </summary>
    public Framebuffer(GraphicsDevice graphicsDevice, Vector2Int size) : this(graphicsDevice)
    {
        Size = size;
    }
    /// <summary>
    /// Creates a RenderTexture with the provided size.
    /// </summary>
    public Framebuffer(GraphicsDevice graphicsDevice, int width, int height) : this(graphicsDevice, new Vector2Int(width, height))
    {

    }

    /// <summary>
    /// Creates a RenderTexture with the size of the window's framebuffer.
    /// </summary>
    public Framebuffer(GraphicsDevice graphicsDevice)
    {
        _graphicsDevice = graphicsDevice;

        _textureId = graphicsDevice.OpenGL.GenTexture();
        _depthTextureId = graphicsDevice.OpenGL.GenTexture();
        _framebufferId = graphicsDevice.OpenGL.GenFramebuffer();
        Size = Vector2Int.Zero;
        AssumeScreenSize = true;

        ColorAttachment = new Texture2D(graphicsDevice, Size.X, Size.Y, _textureId);
        DepthAttachment = new Texture2D(graphicsDevice, Size.X, Size.Y, _depthTextureId);

        Bind();
        BindTextures();
        graphicsDevice.OpenGL.FramebufferTexture2D(FramebufferTarget.Framebuffer, FramebufferAttachment.ColorAttachment0, TextureTarget.Texture2D, _textureId, 0);
        graphicsDevice.OpenGL.FramebufferTexture2D(FramebufferTarget.Framebuffer, FramebufferAttachment.DepthStencilAttachment, TextureTarget.Texture2D, _depthTextureId, 0);

        _graphicsDevice.WindowFramebufferResized += FramebufferResized;
        Unbind();
    }
    
    /// <summary>
    /// Binds only the framebuffer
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
        _graphicsDevice.OpenGL.TexImage2D(TextureTarget.Texture2D, 0, InternalFormat.Depth24Stencil8, (uint)Size.X, (uint)Size.Y, 0, PixelFormat.DepthStencil, PixelType.UnsignedInt248, in IntPtr.Zero);
        UnbindTextures();
    }

    /// <summary>
    /// Binds the Framebuffer color attachment to texture 0 and the depth attachment to texture 1.
    /// </summary>
    public void BindTextures()
    {
        _graphicsDevice.OpenGL.ActiveTexture(TextureUnit.Texture0);
        _graphicsDevice.OpenGL.BindTexture(TextureTarget.Texture2D, _textureId);
        _graphicsDevice.OpenGL.ActiveTexture(TextureUnit.Texture1);
        _graphicsDevice.OpenGL.BindTexture(TextureTarget.Texture2D, _depthTextureId);
    }
    /// <summary>
    /// Unnbinds the Framebuffer color attachment and the depth attachment from texture 0 and 1.
    /// </summary>
    public void UnbindTextures()
    {
        _graphicsDevice.OpenGL.ActiveTexture(TextureUnit.Texture0);
        _graphicsDevice.OpenGL.BindTexture(TextureTarget.Texture2D, 0);
        _graphicsDevice.OpenGL.ActiveTexture(TextureUnit.Texture1);
        _graphicsDevice.OpenGL.BindTexture(TextureTarget.Texture2D, 0);
    }

    /// <summary>
    /// Unbinds the framebuffer.
    /// </summary>
    public void Unbind()
    {
        _graphicsDevice.OpenGL.BindFramebuffer(FramebufferTarget.Framebuffer, 0);
    }

    private void FramebufferResized(Vector2Int size)
    {
        if (AssumeScreenSize) ResizeBuffers();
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