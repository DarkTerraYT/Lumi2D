using Silk.NET.Maths;

namespace Lumi2D.Core.Math;

public struct Vector2Int(int x, int y)
{
    public int X = x;
    public int Y = y;
    
    internal Vector2D<int> Silk => new Vector2D<int>(X, Y);
    
    public static implicit operator Vector2Int(Vector2Double v) => new Vector2Int((int)v.X, (int)v.Y);
    public static implicit operator Vector2Int(Vector2 v) => new Vector2Int((int)v.X, (int)v.Y);
    
    public static Vector2Int operator / (Vector2Int a, Vector2Int b) => new Vector2Int(a.X / a.X, a.Y / a.Y);
    public static Vector2Int operator * (Vector2Int a, Vector2Int b) => new Vector2Int(a.X * a.X, a.Y * a.Y);
    public static Vector2Int operator + (Vector2Int a, Vector2Int b) => new Vector2Int(a.X + a.X, a.Y + a.Y);
    public static Vector2Int operator - (Vector2Int a, Vector2Int b) => new Vector2Int(a.X - a.X, a.Y - a.Y);
}