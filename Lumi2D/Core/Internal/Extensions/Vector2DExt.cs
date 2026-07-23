using Lumi2D.Core.Math;
using Silk.NET.Maths;

namespace Lumi2D.Core.Internal.Extensions;

internal static class Vector2DExt
{
    public static Vector2Int ToLumi(this Vector2D<int> v)
    {
        return new Vector2Int(v.X, v.Y);
    }
    public static Vector2 ToLumi(this Vector2D<float> v)
    {
        return new Vector2(v.X, v.Y);
    }
    public static Vector2Double ToLumi(this Vector2D<double> v)
    {
        return new Vector2Double(v.X, v.Y);
    }
}