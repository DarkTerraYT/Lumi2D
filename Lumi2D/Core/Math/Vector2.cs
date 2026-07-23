using Silk.NET.Maths;

namespace Lumi2D.Core.Math;

public struct Vector2(float x, float y)
{
    public float X = x;
    public float Y = y;

    internal Vector2D<float> Silk => new Vector2D<float>(X, Y);
    
    public static implicit operator Vector2(Vector2Double v) => new Vector2((float)v.X, (float)v.Y);
    
    public static Vector2 operator / (Vector2 a, Vector2 b) => new Vector2(a.X / a.X, a.Y / a.Y);
    public static Vector2 operator * (Vector2 a, Vector2 b) => new Vector2(a.X * a.X, a.Y * a.Y);
    public static Vector2 operator + (Vector2 a, Vector2 b) => new Vector2(a.X + a.X, a.Y + a.Y);
    public static Vector2 operator - (Vector2 a, Vector2 b) => new Vector2(a.X - a.X, a.Y - a.Y);
}