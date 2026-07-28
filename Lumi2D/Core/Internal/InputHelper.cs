using Lumi2D.Core.Enums;
using Silk.NET.Input;

namespace Lumi2D.Core.Internal;

internal static class InputHelper
{
    public static Keys ToLumi(this Key key)
    {
        switch (key)
        {
            case Key.World1:
                return Keys.Number1;
            case Key.World2:
                return Keys.Number2;
            default: return (Keys)key;
        }
    }
    public static MouseButtons ToLumi(this MouseButton button)
    {
        return (MouseButtons)button;
    }
}