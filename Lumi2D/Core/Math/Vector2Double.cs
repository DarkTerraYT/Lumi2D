using Silk.NET.Maths;

namespace Lumi2D.Core.Math;

public struct Vector2Double(double x, double y)
{
    public double X = x;
    public double Y = y;
    
    internal Vector2D<double> Silk => new Vector2D<double>(X, Y);
    
    public static Vector2Double operator / (Vector2Double a, Vector2Double b) => new Vector2Double(a.X / a.X, a.Y / a.Y);
    public static Vector2Double operator * (Vector2Double a, Vector2Double b) => new Vector2Double(a.X * a.X, a.Y * a.Y);
    public static Vector2Double operator + (Vector2Double a, Vector2Double b) => new Vector2Double(a.X + a.X, a.Y + a.Y);
    public static Vector2Double operator - (Vector2Double a, Vector2Double b) => new Vector2Double(a.X - a.X, a.Y - a.Y);
}