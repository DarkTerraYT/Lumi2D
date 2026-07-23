using Lumi2D.Core.Enums;

namespace Lumi2D.Core.Input;

public class Keyboard
{
    private readonly HashSet<Keys> _keysPressed = [];
    private readonly HashSet<Keys> _keysReleased = [];
    private readonly HashSet<Keys> _keysDown = [];
    private readonly HashSet<Keys> _keysUp = [];
    
    public bool IsPressed(Keys key) => _keysPressed.Contains(key);
    public bool IsReleased(Keys key) => _keysReleased.Contains(key);
    public bool IsDown(Keys key) => _keysDown.Contains(key);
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
        _keysReleased.Remove(key);
    }
    internal void Release(Keys key)
    {
        _keysUp.Add(key);
        _keysReleased.Add(key);
        
        _keysDown.Remove(key);
        _keysPressed.Remove(key);
    }
}