using System.Drawing;
using Lumi2D.Core;
using Lumi2D.Core.Enums;
using Lumi2D.Core.Math;
using Lumi2D.Core.Resources;

namespace ExampleGame;

public class Game(WindowInfo windowInfo) : GameWindow(windowInfo)
{
    private SpriteBatch spriteBatch;
    private Texture2D tree;
    
    Vector2Double _playerPosition = new(300, 200);
    
    protected override void Initialize()
    {
        spriteBatch = new SpriteBatch(GraphicsDevice);
        GraphicsDevice.SetClearColor(Color.CornflowerBlue);
        tree = Texture2D.FromFile(GraphicsDevice, "Assets/tree.png");
    }

    protected override void Update(double deltaTime)
    {
        if (Keyboard.IsDown(Keys.A))
        {
            _playerPosition.X -= (100 * deltaTime);
        }
        if (Keyboard.IsDown(Keys.D))
        {
            _playerPosition.X += (100 * deltaTime);
        }
        if (Keyboard.IsDown(Keys.W))
        {
            _playerPosition.Y -= (100 * deltaTime);
        }
        if (Keyboard.IsDown(Keys.S))
        {
            _playerPosition.Y += (100 * deltaTime);
        }
    }

    protected override void Render(double deltaTime)
    {
        GraphicsDevice.ClearScreen();
        
        spriteBatch.Start();
        spriteBatch.DrawRect(new Vector2Int(0, GraphicsDevice.FramebufferSize.Y - 100), new Vector2Int(GraphicsDevice.FramebufferSize.X, 100), Color.Green);
        spriteBatch.DrawTexture(_playerPosition, tree);
        spriteBatch.End(true);
    }
}