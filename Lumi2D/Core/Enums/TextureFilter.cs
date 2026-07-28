namespace Lumi2D.Core.Enums;


/// <summary>
/// Texture filtering descriptions. No mipmap options as 2D games should not use those.
/// </summary>
public enum TextureFilter
{
    /// <summary>
    /// Always use linear filtering
    /// </summary>
    Linear,
    /// <summary>
    /// Always use nearest filtering
    /// </summary>
    Nearest,
    /// <summary>
    /// Use linear when downscaling, nearest when upscaling
    /// </summary>
    MinLinearMagNearest,
    /// <summary>
    /// Use nearest when downscaling, linear when upscaling
    /// </summary>
    MinNearestMagLinear,
}