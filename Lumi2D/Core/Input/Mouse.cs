using Lumi2D.Core.Enums;
using Lumi2D.Core.Math;
using Silk.NET.Maths;

namespace Lumi2D.Core.Input;

/// <summary>
/// Stores all input info related to the mouse.
/// </summary>
public class Mouse
{
    private Vector2Int _delta = new(0, 0);
    private Vector2Int _position = new(0, 0);
    private Vector2Int _scrollDelta = new(0, 0);
    private Vector2Int _scrollPosition = new(0, 0);

    /// <summary>
    /// The current position of the mouse.
    /// </summary>
    public Vector2Int Position
    {
        get => _position;
        internal set
        {
            _delta = _position - value;
            _position = value;
        }
    }
    /// <summary>
    /// The mouse movement since last frame
    /// </summary>
    public Vector2Int Delta => _delta;
    /// <summary>
    /// The scrollbar movement since last frame
    /// </summary>
    public Vector2Int ScrollDelta => _scrollDelta;
    /// <summary>
    /// The current position of the scroll wheel
    /// </summary>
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
    
    /// <summary>
    /// Checks if the mouse button was pressed this frame
    /// </summary>
    public bool IsPressed(MouseButtons button) => _buttonsPressed.Contains(button);
    /// <summary>
    /// Checks if the mouse button was released this frame
    /// </summary>
    public bool IsReleased(MouseButtons button) => _buttonsReleased.Contains(button);
    /// <summary>
    /// Checks if the mouse button is currently down
    /// </summary>
    public bool IsDown(MouseButtons button) => _buttonsDown.Contains(button);
    /// <summary>
    /// Checks if the mouse button is currently up
    /// </summary>
    public bool IsUp(MouseButtons button) => _buttonsUp.Contains(button);

    internal void ClearFrameDependent()
    {
        _buttonsPressed.Clear();
        _buttonsReleased.Clear();
    }

    internal void Press(MouseButtons button)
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