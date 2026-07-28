using System.Drawing;
using Lumi2D.Core;
using Lumi2D.Core.Input;
using Lumi2D.Core.Math;

namespace ExampleGame;

public class Button
{
    public Vector2 Position { get; set; }
    public Vector2 Size { get; set; }

    private Rect Rect => new Rect(Position, Size);
    
    public Color Color { get; set; }
    
    public void MouseClicked(Mouse mouse)
    {
        if (mouse.Position.X >= Rect.Left && mouse.Position.X <= Rect.Right && mouse.Position.Y >= Rect.Top &&
            mouse.Position.Y <= Rect.Bottom)
        {
            Clicked?.Invoke();
        }
    }

    public event Action? Clicked;
    
    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.DrawRect(Position, Size, Color);
    }
}