using System.Drawing;
using Lumi2D.Core.Internal.Extensions;
using Lumi2D.Core.Math;
using Silk.NET.Maths;
using Silk.NET.OpenGL;
using Silk.NET.Windowing;

namespace Lumi2D.Core.Resources;

/// <summary>
/// The GraphicsDevice used for rendering. You pass this into any rendering resource or anything that may render to the screen. Use this to change certain rendering behaviors.
/// </summary>
public class GraphicsDevice
{
    internal GraphicsDevice(GameWindow window)
    {
        OpenGL = window.SilkWindow.CreateOpenGL();
        _window = window.SilkWindow;
        _window.FramebufferResize += OnFramebufferResized;
        Blend = true;
        UseSrgb = false;
        UseMultisampling = true;
        BackfaceCulling = false;
        OpenGL.CullFace(TriangleFace.Back);
        OpenGL.FrontFace(FrontFaceDirection.Ccw);
        OpenGL.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);
    }

    
    /// <summary>
    /// Enable or disable alpha blending. Defaults as enabled.
    /// </summary>
    public bool Blend 
    {
        get;
        set
        {
            field = value;
            if (value)
            {
                OpenGL.Enable(EnableCap.Blend);
            }
            else
            {
                OpenGL.Disable(EnableCap.Blend);
            }
        }
    }
    
    /// <summary>
    /// Whether to use SRGB or not. Defaults as unused.
    /// </summary>
    public bool UseSrgb
    {
        get;
        set
        {
            field = value;
            if (value)
            {
                OpenGL.Enable(EnableCap.FramebufferSrgb);
            }
            else
            {
                OpenGL.Disable(EnableCap.FramebufferSrgb);
            }
        }
    }

    /// <summary>
    /// Whether to multisample or not. Defaults as used.
    /// </summary>
    public bool UseMultisampling
    {
        get;
        set
        {
            field = value;
            if (value)
            {
                OpenGL.Enable(EnableCap.Multisample);
            }
            else
            {
                OpenGL.Disable(EnableCap.Multisample);
            }
        }
    }

    /// <summary>
    /// Whether to cull backfaces or not. A backface has clockwise vertex order. Defaults as unused.
    /// </summary>
    // TODO: Make this public once the SpriteBatch actually works with this correctly.
    private bool BackfaceCulling
    {
        get;
        set
        {
            field = value;
            if (value)
            {
                OpenGL.Enable(EnableCap.CullFace);
            }
            else
            {
                OpenGL.Disable(EnableCap.CullFace);
            }
        }
    }
    
    private IWindow _window;
    internal GL OpenGL;
    
    /// <summary>
    /// Event for when the framebuffer is resized.
    /// </summary>
    public event Action<Vector2Int>? FramebufferResized;

    /// <summary>
    /// The size of the framebuffer
    /// </summary>
    public Vector2Int FramebufferSize => _window.FramebufferSize.ToLumi();

    private void OnFramebufferResized(Vector2D<int> framebuffer)
    {
        OpenGL.Viewport(0, 0, (uint)framebuffer.X, (uint)framebuffer.Y);
        FramebufferResized?.Invoke(framebuffer.ToLumi());
    }
    
    /// <summary>
    /// Sets the color to clear the screen to when <see cref="ClearScreen"/> is called.
    /// </summary>
    /// <param name="c">The color to clear the screen to</param>
    public void SetClearColor(Color c)
    {
        OpenGL.ClearColor(c.R / 255f, c.G / 255f, c.B / 255f, c.A / 255f);
    }

    /// <summary>
    /// Clear the framebuffer's color and depth
    /// </summary>
    public void ClearScreen()
    {
        OpenGL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
    }
    
}