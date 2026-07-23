using System.Runtime.InteropServices;
using Silk.NET.Maths;

namespace Lumi2D.Core.Internal.OpenGL.VertexTypes;

[StructLayout(LayoutKind.Sequential)]
internal struct VertexPositionTexCoordColor(Vector2D<float> position, Vector2D<float> texCoord, Vector4D<float> color)
{
    public Vector2D<float> Position = position;
    public Vector2D<float> TexCoord = texCoord;
    public Vector4D<float> Color = color;
}