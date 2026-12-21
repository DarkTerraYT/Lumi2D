using Lumi2D;
using Lumi2D.Core;
using Lumi2D.Core.Math;
using Silk.NET.Maths;

namespace ExampleGame;

class Program
{
    static void Main(string[] args)
    {
        Logger.WriteToFile = true; // makes our log write to a file. Helpful if you hide the log window or to see logs after the program has closed. All log calls will be written.
        Game window = new Game(new WindowInfo(new Vector2Int(800, 600), "Example Game") { SampleCount = 4 /* 4 is a good number of sample that balances visual clarity and performance. Use 2 if targeting lower end hardware. */});
        window.Run();
    }
}