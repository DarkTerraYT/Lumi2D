using Lumi2D;
using Lumi2D.Core;
using Silk.NET.Maths;

namespace ExampleGame;

class Program
{
    static void Main(string[] args)
    {
        Game window = new Game(new WindowInfo(new Vector2D<int>(800, 600), "Example Game"));
        window.Run();
    }
}