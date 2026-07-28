using Lumi2D.Core.Math;
using Silk.NET.Maths;

namespace Lumi2D.Core;

/// <summary>
/// Represents a 2D Camera.
/// </summary>
public class Camera2D
{
    /// <summary>
    /// Create a camera with the default zoom, offset, target and rotation.
    /// </summary>
    public Camera2D() {}
    
    /// <summary>
    /// Create a Camera with the provided zoom, offset, target and rotation.
    /// </summary>
    public Camera2D(float zoom, Vector2 offset, Vector2 target, float rotation)
    {
        Zoom = zoom;
        Offset = offset;
        Target = target;
        Rotation = rotation;
    }

    /// <summary>
    /// How much the camera zooms in (scales the world)
    /// </summary>
    public float Zoom { get; set; } = 1.0f;
    
    /// <summary>
    /// How much to move the camera away from the target
    /// </summary>
    public Vector2 Offset { get; set; } = Vector2.Zero;
    /// <summary>
    /// What the camera looks at
    /// </summary>
    public Vector2 Target { get; set; } = Vector2.Zero;

    /// <summary>
    /// How much to rotate the camera on the z axis (roll) in degrees.
    /// </summary>
    public float Rotation
    {
        get;
        set => field = value % 360.0f;
    }

    internal Matrix4X4<float> GetMatrix()
    {
        Matrix4X4<float> origin = Matrix4X4.CreateTranslation(-Target.X, -Target.Y, 0.0f);
        Matrix4X4<float> rotation = Matrix4X4.CreateFromYawPitchRoll(0, 0, float.DegreesToRadians(Rotation));
        Matrix4X4<float> zoom = Matrix4X4.CreateScale(Zoom, Zoom, 1.0f);
        Matrix4X4<float> translation = Matrix4X4.CreateTranslation(Offset.X, Offset.Y, 0.0f);
        
        return translation * rotation * zoom * origin;
    }
}