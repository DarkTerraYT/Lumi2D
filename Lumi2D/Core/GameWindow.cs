using Lumi2D.Core.Input;
using Lumi2D.Core.Internal;
using Lumi2D.Core.Math;
using Lumi2D.Core.Resources;
using Silk.NET.Core;
using Silk.NET.Input;
using Silk.NET.Windowing;
using StbImageSharp;
using Vector2 = System.Numerics.Vector2;

namespace Lumi2D.Core;

public class GameWindow
{
    internal IWindow SilkWindow;
    private IInputContext _inputContext;
    public GraphicsDevice GraphicsDevice { get; private set; }

    private Keyboard _keyboard;
    public Keyboard Keyboard => _keyboard;
    
    private Mouse _mouse;
    public Mouse Mouse => _mouse;

    public GameWindow(WindowInfo windowInfo)
    {
        WindowOptions option = WindowOptions.Default with
        {
            Size = windowInfo.Size.Silk,
            Title = windowInfo.Title,
        };
        
        SilkWindow = Window.Create(option);
        SilkWindow.Load += OnLoad;
        SilkWindow.Update += OnUpdate;
        SilkWindow.Render += OnRender;
        
        _mouse = new Mouse();
        _keyboard = new Keyboard();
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

    private void OnLoad()
    {
        _inputContext = SilkWindow.CreateInput();
        foreach (IKeyboard keyboard in _inputContext.Keyboards)
        {
            keyboard.KeyDown += OnKeyDown;
            keyboard.KeyUp += OnKeyUp;
        }

        foreach (IMouse mouse in _inputContext.Mice)
        {
            mouse.MouseMove += OnMouseMove;
            mouse.MouseDown += OnMouseDown;
            mouse.MouseUp += OnMouseUp;
            mouse.Scroll += OnScroll;
        }
        GraphicsDevice = new GraphicsDevice(this);
        Initialize();
    }

    private void OnScroll(IMouse mouse, ScrollWheel scrollWheel)
    {
        _mouse.ScrollPosition = new Vector2Int((int)scrollWheel.X, (int)scrollWheel.Y);
    }

    private void OnMouseUp(IMouse mouse, MouseButton button)
    {
        _mouse.Release(button.ToLumi());
    }

    private void OnMouseDown(IMouse mouse, MouseButton button)
    {
        _mouse.Press(button.ToLumi());
    }

    private void OnMouseMove(IMouse mouse, Vector2 position)
    {
        _mouse.Position = new Vector2Int((int)position.X, (int)position.Y);
    }

    protected virtual void Initialize() {}

    public void Close()
    {
        SilkWindow.Close();
    }
    
    private void OnKeyDown(IKeyboard keyboard, Key key, int scanCode)
    {
        Keyboard.Press(key.ToLumi());
    }
    private void OnKeyUp(IKeyboard keyboard, Key key, int scanCode)
    {
        Keyboard.Release(key.ToLumi());
    }

    private void OnUpdate(double deltaTime)
    {
        Update(deltaTime);
    }

    protected virtual void Update(double deltaTime)
    {
        
    }

    private void OnRender(double deltaTime)
    {
        Render(deltaTime);
        ClearInput();
    }

    private void ClearInput()
    {
        _keyboard.ClearFrameDependent();
        _mouse.ClearFrameDependent();
    }

    protected virtual void Render(double deltaTime)
    {
        
    }
}