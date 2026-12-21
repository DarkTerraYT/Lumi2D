using System.Drawing;
using Lumi2D.Core.Extensions;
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
        _window.FramebufferResize += OnWindowResized;
        Blend = true;
        DepthTesting = true;
        UseSrgb = false;
        UseMultisampling = false;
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

    ///<summary>
    /// Enable or disable depth testing. Defaults as enabled.
    /// </summary>
    public bool DepthTesting
    {
        get;
        set
        {
            field = value;
            if (value)
            {
                OpenGL.Enable(EnableCap.DepthTest);
            }
            else
            {
                OpenGL.Disable(EnableCap.DepthTest);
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
    /// Whether to use MSAA. Defaults as unused.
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
                OpenGL.Enable(EnableCap.SampleAlphaToCoverage);
            }
            else
            {
                OpenGL.Disable(EnableCap.Multisample);
                OpenGL.Disable(EnableCap.SampleAlphaToCoverage);
            }
        }
    }
    
    private IWindow _window;

    /// <summary>
    /// Advanced: access to the OpenGL 3.3 API. Any state manually changed you will own.
    /// </summary>
    /// <remarks>This may be removed at any time in the case OpenGL is no longer the sole api.</remarks>
    public GL OpenGL;
    
    /// <summary>
    /// Event for when the framebuffer is resized. This may be due to the window resizing if there is no framebuffer active.
    /// </summary>
    public event Action<Vector2Int>? FramebufferResized;
    /// <summary>
    /// Event for when the window's framebuffer is resized.
    /// </summary>
    public event Action<Vector2Int>? WindowFramebufferResized;

    /// <summary>
    /// The size of the currently active framebuffer
    /// </summary>
    public Vector2Int FramebufferSize => ActiveFramebuffer?.Size ?? WindowFramebufferSize;
    /// <summary>
    /// The size of the window's framebuffer
    /// </summary>
    public Vector2Int WindowFramebufferSize => _window.FramebufferSize.ToLumi();

    /// <summary>
    /// The currently active framebuffer. If this is null then the current framebuffer belongs to the window.
    /// </summary>
    public Framebuffer? ActiveFramebuffer
    {
        get;
        set
        {
            field?.Resized -= OnFramebufferResized;
            field = value;
            OpenGL.Viewport(0, 0, (uint)FramebufferSize.X, (uint)FramebufferSize.Y);
            field?.Resized += OnFramebufferResized;
        }
    }

    private void OnFramebufferResized(Vector2Int size)
    {
        FramebufferResized?.Invoke(FramebufferSize);
    }
    private void OnWindowResized(Vector2D<int> size)
    {
        OpenGL.Viewport(0, 0, (uint)size.X, (uint)size.Y);
        WindowFramebufferResized?.Invoke(size.ToLumi());
        if (ActiveFramebuffer == null) FramebufferResized?.Invoke(size.ToLumi());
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