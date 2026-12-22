using System.Drawing;
using Silk.NET.Maths;

namespace Lumi2D.Core.Extensions;

/// <summary>
/// Helpful color extension methods.
/// </summary>
public static class ColorExt
{
    public static Vector4D<float> ToVector4(this Color color)
    {
        return new Vector4D<float>(color.R / 255f, color.G / 255f, color.B / 255f, color.A / 255f);
    }
    
    private static byte ToSrgb(byte val)
    {
        float floatVal = val / 255.0f;

        float srgb = 0;
        
        if (floatVal <= 0.0031308f)
        {
            srgb = floatVal * 12.92f;
        }
        else
        {
            srgb = 1.055f * MathF.Pow(floatVal, (1.0f / 2.4f)) - 0.055f;
        }

        return (byte)MathF.Round(srgb * 255);
    }
    private static byte ToLinear(byte val)
    {
        float floatVal = val / 255.0f;

        float srgb = 0;
        
        if (floatVal <= 0.04045)
        {
            srgb = floatVal / 12.92f;
        }
        else
        {
            srgb = MathF.Pow((floatVal + 0.055f) / 1.055f, 2.4f);
        }

        return (byte)MathF.Round(srgb * 255);
    }
    
    /// <summary>
    /// Converts a Color to SRGB assuming it's in linear space.
    /// </summary>
    public static Color ToSrgb(this Color c)
    {
        return Color.FromArgb(c.A, ToSrgb(c.R), ToSrgb(c.G), ToSrgb(c.B));
    }
    /// <summary>
    /// Converts a Color to linear assuming it's in SRGB space.
    /// </summary>
    public static Color ToLinear(this Color c)
    {
        return Color.FromArgb(c.A, ToLinear(c.R), ToLinear(c.G), ToLinear(c.B));
    }
}