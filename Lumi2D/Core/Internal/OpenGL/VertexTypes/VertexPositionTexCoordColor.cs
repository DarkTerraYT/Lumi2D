using System.Runtime.InteropServices;
using Silk.NET.Maths;

namespace Lumi2D.Core.Internal.OpenGL.VertexTypes;

[StructLayout(LayoutKind.Sequential)]
internal struct VertexPositionTexCoordColor(Vector3D<float> position, Vector2D<float> texCoord, Vector4D<float> color)
{
    public VertexPositionTexCoordColor(Vector3D<float> position, Vector4D<float> color) : this(position, Vector2D<float>.Zero, color) {}
    
    public Vector3D<float> Position = position;
    public Vector2D<float> TexCoord = texCoord;
    public Vector4D<float> Color = color;
}