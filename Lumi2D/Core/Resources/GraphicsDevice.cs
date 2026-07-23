using System.Drawing;
using Lumi2D.Core.Internal.Extensions;
using Lumi2D.Core.Math;
using Silk.NET.Maths;
using Silk.NET.OpenGL;
using Silk.NET.Windowing;

namespace Lumi2D.Core.Resources;

public class GraphicsDevice
{
    public GraphicsDevice(GameWindow window)
    {
        OpenGL = window.SilkWindow.CreateOpenGL();
        _window = window.SilkWindow;
        _window.FramebufferResize += OnFramebufferResized;
        OpenGL.CullFace(TriangleFace.Back);
        OpenGL.FrontFace(FrontFaceDirection.Ccw);
        OpenGL.Enable(EnableCap.CullFace);
        OpenGL.Enable(EnableCap.Blend);
        OpenGL.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);
    }

    public void EnableBlending(bool enabled)
    {
        if (enabled)
        {
            OpenGL.Enable(EnableCap.Blend);
        }
        else
        {
            OpenGL.Disable(EnableCap.Blend);
        }
        
    }
    
    private IWindow _window;
    internal GL OpenGL;
    
    public event Action<Vector2Int>? FramebufferResized;

    public Vector2Int FramebufferSize => _window.FramebufferSize.ToLumi();

    private void OnFramebufferResized(Vector2D<int> framebuffer)
    {
        OpenGL.Viewport(0, 0, (uint)framebuffer.X, (uint)framebuffer.Y);
        FramebufferResized?.Invoke(framebuffer.ToLumi());
    }
    
    public void SetClearColor(Color c)
    {
        OpenGL.ClearColor(c.R / 255f, c.G / 255f, c.B / 255f, c.A / 255f);
    }

    public void ClearScreen()
    {
        OpenGL.Clear(ClearBufferMask.ColorBufferBit);
    }
    
}