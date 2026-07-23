using Silk.NET.Maths;

namespace Lumi2D.Core;

public struct WindowInfo
{
    public WindowInfo(Vector2D<int> size, string title)
    {
        Size = size;
        Title = title;
    }
    public WindowInfo()
    {
        Size = new Vector2D<int>(800, 600);
        Title = "Lumi2D Window";
    }
    public Vector2D<int> Size;
    public string Title;
}