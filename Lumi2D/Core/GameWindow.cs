using System.Drawing;
using Lumi2D.Core.Internal.OpenGL;
using Lumi2D.Core.Internal.OpenGL.Buffers;
using Lumi2D.Core.Resources;
using Silk.NET.Core;
using Silk.NET.Input;
using Silk.NET.Maths;
using Silk.NET.OpenGL;
using Silk.NET.Windowing;
using StbImageSharp;
using Shader = Lumi2D.Core.Resources.Shader;

namespace Lumi2D.Core;

public class GameWindow
{
    internal IWindow SilkWindow;
    private IInputContext _inputContext;
    public GraphicsDevice GraphicsDevice { get; private set; }

    public GameWindow(WindowInfo windowInfo)
    {
        WindowOptions option = WindowOptions.Default with
        {
            Size = windowInfo.Size,
            Title = windowInfo.Title,
        };
        
        SilkWindow = Silk.NET.Windowing.Window.Create(option);
        SilkWindow.Load += Load;
        SilkWindow.Update += Update;
        SilkWindow.Render += Render;
    }

    public void SetIcon(string filePath)
    {
        ImageResult result = ImageResult.FromMemory(File.ReadAllBytes(filePath), ColorComponents.RedGreenBlueAlpha);
        if (result != null)
        {
            RawImage icon = new RawImage(result.Width, result.Height, new Memory<byte>(result.Data));
            SilkWindow.SetWindowIcon(ref icon);
        }
    }
    
    public void Run()
    {
        SilkWindow.Run();
    }

    private void Load()
    {
        _inputContext = SilkWindow.CreateInput();
        foreach (IKeyboard keyboard in _inputContext.Keyboards)
        {
            keyboard.KeyDown += KeyDown;
        }
        GraphicsDevice = new GraphicsDevice(this);
        OnLoad();
    }
    
    protected virtual void OnLoad() {}

    public void Close()
    {
        SilkWindow.Close();
    }
    
    protected virtual void KeyDown(IKeyboard keyboard, Key key, int keyCode)
    {
        if (key == Key.Escape)
            Close();
    }

    protected virtual void Update(double deltaTime)
    {
        
    }

    
    
    protected virtual void Render(double deltaTime)
    {
        
    }
}