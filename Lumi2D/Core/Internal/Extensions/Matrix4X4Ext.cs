using Silk.NET.Maths;

namespace Lumi2D.Core.Internal.Extensions;

internal static class Matrix4X4Ext
{
    public static float[] ToFloatArray(this Matrix4X4<float> matrix)
    {
        float[] floats =
        [
            matrix.M11, matrix.M21, matrix.M31, matrix.M41,
            matrix.M12, matrix.M22, matrix.M32, matrix.M42,
            matrix.M13, matrix.M23, matrix.M33, matrix.M43,
            matrix.M14, matrix.M24, matrix.M34, matrix.M44
        ];
        return floats;
    }
}