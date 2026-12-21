using Lumi2D.Core;

namespace GettingStarted
{
    internal class Program
    {
        static void Main(string[] args)
        {
            GameWindowOptions options = new GameWindowOptions() { 
                GameInfo = new GameInfo (
                    false // Don't create the audio device -- we don't need it. If you want to use audio make this true
                    ),
                WindowInfo = new WindowInfo (
                    new Lumi2D.Core.Math.Vector2Int(800, 600), // Make our framebuffer be 800 px by 600 px
                    "My First Lumi2D Game" // The window title
                    )
            };
            // Create a new instance of our game using our options. We use the using directive to automatically call dispose when game goes out of scope
            using Game game = new Game(options);
            game.Run(); // run the game.
        }
    }
}
