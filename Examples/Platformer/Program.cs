using Lumi2D.Core;

namespace Platformer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            GameWindowOptions options = new GameWindowOptions()
            {
                WindowInfo = new WindowInfo()
                {
                    Title = "Platformer Scene",
                    Size = new Lumi2D.Core.Math.Vector2Int(1280, 720),
                }
            };

            using Game game = new Game(options);
            game.Run();
        }
    }
}
