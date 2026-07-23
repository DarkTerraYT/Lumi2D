using Lumi2D.Core.Math;
using Silk.NET.Maths;

namespace Lumi2D.Core;

public struct WindowInfo
{
    public WindowInfo(Vector2Int size, string title)
    {
        Size = size;
        Title = title;
    }
    public WindowInfo()
    {
        Size = new Vector2Int(800, 600);
        Title = "Lumi2D Window";
    }
    public Vector2Int Size;
    public string Title;
}