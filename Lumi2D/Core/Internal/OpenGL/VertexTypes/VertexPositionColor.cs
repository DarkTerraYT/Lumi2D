using System.Runtime.InteropServices;
using Silk.NET.Maths;

namespace Lumi2D.Core.Internal.OpenGL.VertexTypes;

[StructLayout(LayoutKind.Sequential)]
internal struct VertexPositionColor(Vector3D<float> position, Vector4D<float> color)
{
    public Vector3D<float> Position = position;
    public Vector4D<float> Color = color;
}