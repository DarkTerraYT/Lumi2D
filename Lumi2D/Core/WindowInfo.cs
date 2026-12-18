using Lumi2D.Core.Math;
using Silk.NET.Maths;

namespace Lumi2D.Core;

/// <summary>
/// Holds the window info.
/// </summary>
public struct WindowInfo
{
    /// <summary>
    /// Create a window info with the provided size and title.
    /// </summary>
    public WindowInfo(Vector2Int size, string title)
    {
        Size = size;
        Title = title;
    }
    /// <summary>
    /// Create a window with the default size of 800, 600 and default title of "Lumi2D Window"
    /// </summary>
    public WindowInfo()
    {
        Size = new Vector2Int(800, 600);
        Title = "Lumi2D Window";
    }
    /// <summary>
    /// The size of the window.
    /// </summary>
    public Vector2Int Size;
    /// <summary>
    /// The name of the window.
    /// </summary>
    public string Title;
    /// <summary>
    /// The file path of the icon. Leave this empty for the default windows icon.
    /// </summary>
    public string IconPath = "";

    /// <summary>
    /// How many samples per pixel to use for multisampling on the window's framebuffer. Set to null or -1 to use the system default. Default value is 0. Note: this only works on the edges of a mesh, not textures.
    /// </summary>
    public int? SampleCount = 0;
}