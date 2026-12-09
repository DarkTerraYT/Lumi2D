using Silk.NET.Maths;

namespace Lumi2D.Core.Math;

/// <summary>
/// A rectangle with a left, right, top and bottom component.
/// </summary>
public struct Rect(float left, float right, float top, float bottom)
{
    /// <summary>
    /// Create a rect with the top left position and size.
    /// </summary>
    public Rect(Vector2 position, Vector2 size) : this(position.X, position.X + size.X, position.Y, position.Y + size.Y) {}

    /// <summary>
    /// The left position
    /// </summary>
    public float Left { get; set; } = left;
    /// <summary>
    /// The right position
    /// </summary>
    public float Right { get; set; } = right;
    /// <summary>
    /// The top position
    /// </summary>
    public float Top { get; set; } = top;
    /// <summary>
    /// The bottom position
    /// </summary>
    public float Bottom { get; set; } = bottom;

    /// <summary>
    /// The width of the rect. This is just <see cref="Right"/> - <see cref="Left"/>
    /// </summary>
    public float Width => Right - Left;
    /// <summary>
    /// The width of the rect. This is just <see cref="Bottom"/> - <see cref="Top"/>
    /// </summary>
    public float Height => Bottom - Top;
    /// <summary>
    /// The size of the rect. 
    /// </summary>
    public Vector2 Size => new Vector2(Width, Height);
    /// <summary>
    /// The top left position of the rect.
    /// </summary>
    public Vector2 Position => new Vector2(Left, Top);
    /// <summary>
    /// The center position of the rect.
    /// </summary>
    public Vector2 Center => new Vector2((Left + Right) / 2, (Top + Bottom) / 2);

    public Vector2 Min
    {
        get =>  new Vector2(Left, Top);
        set
        {
            Left = value.X;
            Top = value.Y;
        }
    }

    public Vector2 Max
    {
        get => new Vector2(Right, Bottom);
        set
        {
            Right = value.X;
            Bottom = value.Y;
        }
    }

    public Box2D<float> Silk => ToSilk();
    
    public Box2D<float> ToSilk() => new(Left, Top, Right, Bottom);
}