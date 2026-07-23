using System.Drawing;
using Lumi2D.Core;
using Lumi2D.Core.Resources;
using Silk.NET.Maths;

namespace ExampleGame;

public class Game(WindowInfo windowInfo) : GameWindow(windowInfo)
{
    private SpriteBatch spriteBatch;
    private Texture2D tree;
    
    protected override void OnLoad()
    {
        spriteBatch = new SpriteBatch(GraphicsDevice);
        GraphicsDevice.SetClearColor(Color.CornflowerBlue);
        tree = Texture2D.FromFile(GraphicsDevice, "Assets/tree.png");
    }

    protected override void Render(double deltaTime)
    {
        GraphicsDevice.ClearScreen();
        
        spriteBatch.Start();
        spriteBatch.DrawRect(new Vector2D<int>(0), new Vector2D<int>(100, 100), Color.White);
        spriteBatch.DrawTexture(new Vector2D<int>(300, 200), tree);
        spriteBatch.End(true);
    }
}