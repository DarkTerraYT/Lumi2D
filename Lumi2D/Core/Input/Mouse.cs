using Lumi2D.Core.Enums;
using Lumi2D.Core.Math;
using Silk.NET.Maths;

namespace Lumi2D.Core.Input;

public class Mouse
{
    private Vector2Int _delta = new(0, 0);
    private Vector2Int _position = new(0, 0);
    private Vector2Int _scrollDelta = new(0, 0);
    private Vector2Int _scrollPosition = new(0, 0);

    public Vector2Int Position
    {
        get => _position;
        internal set
        {
            _delta = _position - value;
            _position = value;
        }
    }
    public Vector2Int Delta => _delta;
    public Vector2Int ScrollDelta => _scrollDelta;
    public Vector2Int ScrollPosition 
    {
        get => _scrollPosition;
        internal set
        {
            _scrollDelta = _scrollPosition - value;
            _scrollPosition = value;
        }
    }
    
    private readonly HashSet<MouseButtons> _buttonsPressed = [];
    private readonly HashSet<MouseButtons> _buttonsReleased = [];
    private readonly HashSet<MouseButtons> _buttonsDown = [];
    private readonly HashSet<MouseButtons> _buttonsUp = [];
    
    public bool IsPressed(MouseButtons button) => _buttonsPressed.Contains(button);
    public bool IsReleased(MouseButtons button) => _buttonsReleased.Contains(button);
    public bool IsDown(MouseButtons button) => _buttonsDown.Contains(button);
    public bool IsUp(MouseButtons button) => _buttonsUp.Contains(button);

    internal void ClearFrameDependent()
    {
        _buttonsPressed.Clear();
        _buttonsReleased.Clear();
    }

    public void Press(MouseButtons button)
    {
        _buttonsDown.Add(button);
        _buttonsPressed.Add(button);
        
        _buttonsUp.Remove(button);
        _buttonsReleased.Remove(button);
    }
    internal void Release(MouseButtons button)
    {
        _buttonsUp.Add(button);
        _buttonsReleased.Add(button);
        
        _buttonsDown.Remove(button);
        _buttonsPressed.Remove(button);
    }
}