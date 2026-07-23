using System.Drawing;
using Silk.NET.Maths;

namespace Lumi2D.Core.Internal.Extensions;

internal static class ColorExt
{
    public static Vector4D<float> ToVector4(this Color color)
    {
        return new Vector4D<float>(color.R / 255f, color.G / 255f, color.B / 255f, color.A / 255f);
    }
}