using Lumi2D.Core.Input;
using Lumi2D.Core;
using Lumi2D.Core.Math;
using Lumi2D.Core.Resources;
using Silk.NET.Core;
using Silk.NET.Input;
using Silk.NET.Windowing;
using StbImageSharp;
using Vector2 = System.Numerics.Vector2;
using Lumi2D.Audio;

namespace Lumi2D.Core;

/// <summary>
/// Represents a window that you will draw on. Contains the main loop (update and render), and initialize as well as input, a graphics device and helper methods to modify the window.
/// </summary>
public class GameWindow : IDisposable
{
    internal IWindow SilkWindow;
    private IInputContext? _inputContext;
    /// <summary>
    /// The graphics device associated with the window. Will be null if <see cref="Run"/> has not been called. 
    /// </summary>
    public GraphicsDevice GraphicsDevice { get; private set; }

    /// <summary>
    /// The audio device associated with this game. Null if <see cref="Options"/>.GameInfo.EnableAudio is false.
    /// </summary>
    public AudioDevice? AudioDevice { get; }

    private Keyboard _keyboard;
    /// <summary>
    /// The keyboard input manager.
    /// </summary>
    public Keyboard Keyboard => _keyboard;
    
    private Mouse _mouse;
    /// <summary>
    /// The mouse input manager.
    /// </summary>
    public Mouse Mouse => _mouse;

    private IMouse? _mainMouse = null;

    /// <summary>
    /// Creates a window with the specified window info.
    /// </summary>
    public GameWindow(WindowInfo windowInfo) : this(new GameWindowOptions(new GameInfo(), windowInfo)) { }
    /// <summary>
    /// Creates a window with the specified window and game info.
    /// </summary>
    public GameWindow(WindowInfo windowInfo, GameInfo gameInfo) : this (new GameWindowOptions(gameInfo, windowInfo)) { }

    /// <summary>
    /// Creates a window with the specified game window options.
    /// </summary>
    public GameWindow(GameWindowOptions options)
    {
        WindowOptions windowOptions = WindowOptions.Default with
        {
            Size = options.WindowInfo.Size.Silk,
            Title = options.WindowInfo.Title,
            Samples = options.WindowInfo.SampleCount
        };

        SilkWindow = Window.Create(windowOptions);
        SilkWindow.Load += OnLoad;
        SilkWindow.Update += OnUpdate;
        SilkWindow.Render += OnRender;

        _mouse = new Mouse();
        _keyboard = new Keyboard();

        if (!string.IsNullOrEmpty(options.WindowInfo.IconPath))
        {
            SetIcon(options.WindowInfo.IconPath);
        }

        if (options.GameInfo.EnableAudio)
        {
            try
            {
                AudioDevice = new AudioDevice();
            }
            catch (Exception e)
            {
                Logger.Error($"Failed to create Audio Device! {e}", "Lumi2D");
            }
        }

        Options = options;
    }

    /// <summary>
    /// How long since the window was created
    /// </summary>
    public float Time => (float)SilkWindow.Time;

    private float _timeLastFrame = 0;

    /// <summary>
    /// The time since last frame
    /// </summary>
    public float DeltaTime { get; private set; }

    /// <summary>
    /// The GameWindowOptions this window was created with.
    /// </summary>
    public GameWindowOptions Options { get; }

    /// <summary>
    /// Sets the window icon to the image found at the icon path
    /// </summary>
    public void SetIcon(string filePath)
    {
        ImageResult result = ImageResult.FromMemory(File.ReadAllBytes(filePath), ColorComponents.RedGreenBlueAlpha);
        if (result != null)
        {
            RawImage icon = new RawImage(result.Width, result.Height, new Memory<byte>(result.Data));
            SilkWindow.SetWindowIcon(ref icon);
        }
    }

    /// <summary>
    /// Sets the window icon to the provided image
    /// </summary>
    public void SetIocn(Image image)
    {
        RawImage silk = image.ToSilk();
        SilkWindow.SetWindowIcon(ref silk);
    }

    /// <summary>
    /// Sets the cursor to the provided image at the path or to the default windows cursor if null
    /// </summary>
    public void SetCursor(string? filePath)
    {
        if (_mainMouse == null) return;
        if (filePath == null)
        {
            _mainMouse.Cursor.StandardCursor = StandardCursor.Default;
            _mainMouse.Cursor.Type = CursorType.Standard;
            return;
        }

        _mainMouse.Cursor.Type = CursorType.Custom;
        _mainMouse.Cursor.Image = Image.FromFile(filePath).ToSilk();
    }

    /// <summary>
    /// Sets the cursor to the provided image or to the default windows cursor if null
    /// </summary>
    public void SetCursor(Image? cursor)
    {
        if (_mainMouse == null) return;
        if (cursor == null)
        {
            _mainMouse.Cursor.StandardCursor = StandardCursor.Default;
            _mainMouse.Cursor.Type = CursorType.Standard;
            return;
        }
        _mainMouse.Cursor.Type = CursorType.Custom;
        _mainMouse.Cursor.Image = cursor.ToSilk();
    }

    /// <summary>
    /// Pixel offset based off of top left position of the cursor.
    /// </summary>
    /// <param name="hotspot"></param>
    public void SetCursorHotspot(Vector2Int hotspot)
    {
        if (_mainMouse == null) return;
        _mainMouse.Cursor.HotspotX = hotspot.X;
        _mainMouse.Cursor.HotspotY = hotspot.Y;
    }

    /// <summary>
    /// Hides the cursor. Helpful if you don't want a cursor or you want to draw the cursor yourself.
    /// </summary>
    public void HideCursor()
    {
        if (_mainMouse == null) return;
        _mainMouse.Cursor.CursorMode = CursorMode.Hidden;
    }
    
    /// <summary>
    /// Start the game and show the window.
    /// </summary>
    public void Run()
    {
        try
        {
            SilkWindow.Run();
        }
        catch(Exception e)
        {
            Logger.Crash($"Unhandled exception: {e}");
            Close();
        }
    }

    private void OnLoad()
    {
        _inputContext = SilkWindow.CreateInput();
        GraphicsDevice = new GraphicsDevice(this);
        if (_inputContext == null) return;
        foreach (IKeyboard keyboard in _inputContext.Keyboards)
        {
            keyboard.KeyDown += OnKeyDown;
            keyboard.KeyUp += OnKeyUp;
        }

        _mainMouse = _inputContext.Mice.First();
        _mainMouse.MouseMove += OnMouseMove;
        _mainMouse.MouseDown += OnMouseDown;
        _mainMouse.MouseUp += OnMouseUp;
        _mainMouse.Scroll += OnScroll;
        _timeLastFrame = Time;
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

    /// <summary>
    /// Initialize your game here and load any content you may need.
    /// </summary>
    protected virtual void Initialize() {}

    /// <summary>
    /// Closes the window.
    /// </summary>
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
        DeltaTime = Time - _timeLastFrame;
        _timeLastFrame = Time;
        Update(deltaTime);
    }

    /// <summary>
    /// Called each frame before rendering. All of your logic goes here.
    /// </summary>
    /// <param name="deltaTime">The time in seconds since the last frame.</param>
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

    /// <summary>
    /// Called each frame after Update. Render everything here.
    /// </summary>
    /// <param name="deltaTime"></param>
    protected virtual void Render(double deltaTime)
    {
        
    }

    /// <summary>
    /// Override this method to cleanup anything your game may use (such as an <see cref="AudioDevice"/>)
    /// </summary>
    public virtual void Cleanup()
    {
        
    }
    
    void IDisposable.Dispose()
    {
        Cleanup();
        SilkWindow?.Dispose();
        _inputContext?.Dispose();
    }
}