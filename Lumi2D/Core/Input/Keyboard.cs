using Lumi2D.Core.Enums;

namespace Lumi2D.Core.Input;

/// <summary>
/// Stores all input info related to the keyboard.
/// </summary>
public class Keyboard
{
    private readonly HashSet<Keys> _keysPressed = [];
    private readonly HashSet<Keys> _keysReleased = [];
    private readonly HashSet<Keys> _keysDown = [];
    private readonly HashSet<Keys> _keysUp = [];
    
    /// <summary>
    /// 
    /// </summary>
    public Keyboard()
    {
        foreach(Keys key in Enum.GetValues<Keys>())
        {
            _keysUp.Add(key);
        }
    }

    /// <summary>
    /// Checks if a key was pressed this frame
    /// </summary>
    public bool IsPressed(Keys key) => _keysPressed.Contains(key);
    /// <summary>
    /// Checks if a key was released this frame
    /// </summary>
    public bool IsReleased(Keys key) => _keysReleased.Contains(key);
    /// <summary>
    /// Checks if a key is currently down
    /// </summary>
    public bool IsDown(Keys key) => _keysDown.Contains(key);
    /// <summary>
    /// Checks if a key is currently up
    /// </summary>
    public bool IsUp(Keys key) => _keysUp.Contains(key);

    internal void ClearFrameDependent()
    {
        _keysPressed.Clear();
        _keysReleased.Clear();
    }

    internal void Press(Keys key)
    {
        _keysDown.Add(key);
        _keysPressed.Add(key);
        
        _keysUp.Remove(key);
    }
    internal void Release(Keys key)
    {
        _keysUp.Add(key);
        _keysReleased.Add(key);
        
        _keysDown.Remove(key);
    }
}