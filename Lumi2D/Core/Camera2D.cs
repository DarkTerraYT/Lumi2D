using Lumi2D.Core.Math;
using Silk.NET.Maths;

namespace Lumi2D.Core;

/// <summary>
/// Represents a 2D Camera. The default values all mimic the behavior of a sprite batch without a camera.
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
    public Camera2D(float zoom, Vector2 offset, Vector2 target, float rotation, float? orthographicHeight = null, Vector2? screenOrigin = null)
    {
        Zoom = zoom;
        Offset = offset;
        Target = target;
        Rotation = rotation;
        OrthographicHeight = orthographicHeight;
        ScreenOrigin = screenOrigin ?? Vector2.Zero;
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
    /// The height of the projection. Set to null to default to the window's height. Default value is null.
    /// </summary>
    public float? OrthographicHeight = null;

    /// <summary>
    /// The maximum depth of sprites. By default, this is one.
    /// </summary>
    public float MaxDepth = 1.0f;

    /// <summary>
    /// If this is true then vertex positions will be in clip space (-1 -> 1 in all 3 axis), which is what the projection matrix transforms vertex positions into. To learn more about NDC see <see href="https://learnopengl.com/Getting-started/Coordinate-Systems"/>.<br/>
    /// You should usually have this set to false.
    /// </summary>
    public bool NoProjection = false;
    
    /// <summary>
    /// Where on the screen 0,0 is. Vector2.Zero is the top left and Vector2.One is the bottom right.
    /// </summary>
    public Vector2 ScreenOrigin = Vector2.Zero;

    /// <summary>
    /// Where or not +Y means up or down. By default, this is false meaning -Y is up.
    /// </summary>
    public bool PositiveUp = false;
    
    
    /// <summary>
    /// How much to rotate the camera on the z axis (roll) in degrees.
    /// </summary>
    public float Rotation
    {
        get;
        set => field = value % 360.0f;
    }

    /// <summary>
    /// Converts a point on the screen to a point in the world.
    /// </summary>
    /// <param name="screenPosition">Position in screen space</param>
    /// <param name="screenSize">Screen size</param>
    public Vector2 ScreenToWorld(Vector2 screenPosition, Vector2 screenSize)
    {
        float ndcX = 2 * screenPosition.X / screenSize.X - 1;
        float ndcY = 1 - 2 * screenPosition.Y / screenSize.Y;

        Matrix4X4<float> view = GetViewMatrix();
        Matrix4X4<float> projection = GetProjectionMatrix(screenSize.Y, screenSize.X / screenSize.Y);

        Matrix4X4.Invert(view, out view);
        Matrix4X4.Invert(projection, out projection);

        Vector4D<float> point = Vector4D.Transform(new Vector4D<float>(ndcX, ndcY, 0, 1), projection);
        point = Vector4D.Transform(point, view);
        
        return new Vector2(point.X / point.W, point.Y / point.W);
    }

    /// <summary>
    /// Converts a point in the world to a point on screen. 
    /// </summary>
    /// <param name="worldPosition">Position in world space</param>
    /// <param name="screenSize">Screen size</param>
    public Vector2 WorldToScreen(Vector2 worldPosition, Vector2 screenSize)
    {
        Matrix4X4<float> view = GetViewMatrix();
        Matrix4X4<float> projection = GetProjectionMatrix(screenSize.Y, screenSize.X / screenSize.Y);
        Vector4D<float> point = Vector4D.Transform(new Vector4D<float>(worldPosition.X, worldPosition.Y, 0, 1), view);
        point = Vector4D.Transform(point, projection);
        
        float ndcX = point.X / point.W;
        float ndcY = point.Y / point.W;
        
        return new Vector2((ndcX + 1) / 2 * screenSize.X, (1 - ndcY) / 2 * screenSize.Y);
    }
    
    /// <summary>
    /// Returns the view matrix of the camera (translation, rotation and zoom)
    /// </summary>
    /// <returns></returns>
    public Matrix4X4<float> GetViewMatrix()
    {
        Matrix4X4<float> origin = Matrix4X4.CreateTranslation(-Target.X, -Target.Y, 0.0f);
        Matrix4X4<float> rotation = Matrix4X4.CreateFromYawPitchRoll(0, 0, float.DegreesToRadians(Rotation));
        Matrix4X4<float> zoom = Matrix4X4.CreateScale(Zoom, Zoom, 1.0f);
        Matrix4X4<float> translation = Matrix4X4.CreateTranslation(Offset.X, Offset.Y, 0.0f);
        
        return origin * rotation * zoom * translation;
    }

    /// <summary>
    /// Returns the orthographic projection matrix of the camera
    /// </summary>
    /// <param name="windowHeight"></param>
    /// <param name="aspectRatio"></param>
    public Matrix4X4<float> GetProjectionMatrix(float windowHeight, float aspectRatio)
    {
        if (NoProjection) return Matrix4X4<float>.Identity;
        float height = OrthographicHeight.GetValueOrDefault(windowHeight);
        float width = height * aspectRatio;
        return Matrix4X4.CreateOrthographicOffCenter(-width * ScreenOrigin.X, width * (1 - ScreenOrigin.X),
            height * (1 - ScreenOrigin.Y), -height * ScreenOrigin.Y, -1, 1);
    }
}