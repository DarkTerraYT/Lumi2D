namespace Lumi2D.Core.Enums;

/// <summary>
/// Texture wrapping descriptions
/// </summary>
public enum TextureWrap
{
    /// <summary>
    /// Always wrap
    /// </summary>
    Wrap,
    /// <summary>
    /// Always clamp to edges
    /// </summary>
    Clamp,
    /// <summary>
    /// Wrap horizontally, and clamp to edges vertically
    /// </summary>
    WrapHClampV,
    /// <summary>
    /// Clamp to edges horizontally and wrap vertically
    /// </summary>
    ClampHWrapV
}