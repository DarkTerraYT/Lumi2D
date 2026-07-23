using Lumi2D;
using Lumi2D.Core;
using Lumi2D.Core.Math;
using Silk.NET.Maths;

namespace ExampleGame;

class Program
{
    static void Main(string[] args)
    {
        Game window = new Game(new WindowInfo(new Vector2Int(800, 600), "Example Game"));
        window.Run();
    }
}