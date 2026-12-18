using System.Drawing;
using Lumi2D.Core;
using Lumi2D.Core.Enums;
using Lumi2D.Core.Extensions;
using Lumi2D.Core.Math;
using Lumi2D.Core.Resources;
using Lumi2D.Text;

namespace ExampleGame;

public class Game(WindowInfo windowInfo) : GameWindow(windowInfo)
{
    private SpriteBatch spriteBatch;
    private Texture2D tree;
    
    Vector2Double _playerPosition = new(300, 200);
    
    private List<Button> _buttons = new();

    private Font Font;
    
    private int sides = 3;
    private float rotation = 0;
    
    private Camera2D _camera = new Camera2D();
    
    protected override void Initialize()
    {
        spriteBatch = new SpriteBatch(GraphicsDevice);
        GraphicsDevice.SetClearColor(Color.CornflowerBlue);
        GraphicsDevice.UseMultisampling = true;
        tree = Texture2D.FromFile(GraphicsDevice, "Assets/tree.png");
        tree.Sampler = Sampler.PixelDefault;

        Font = Font.DefaultMSDF(GraphicsDevice);
        
        var addSideBtn = new Button { Color = Color.White, Position = new Vector2(0, 0), Size = new Vector2(100, 50) };
        addSideBtn.Clicked += () =>
        {
            sides++;
        };

        var removeSideBtn = new Button
            { Color = Color.Red, Position = new Vector2(200, 0), Size = new Vector2(100, 50) };
        removeSideBtn.Clicked += () =>
        {
            sides--;
            if (sides < 3) sides = 3;
        };

        var rotateBtn = new Button { Color = Color.Blue, Position = new Vector2(400, 0), Size = new Vector2(100, 50) };
        rotateBtn.Clicked += () =>
        {
            rotation += 1;
        };
        var resetRotateBtn = new Button
            { Color = Color.Green, Position = new Vector2(600, 0), Size = new Vector2(100, 50) };
        resetRotateBtn.Clicked += () =>
        {
            rotation = 0;
        };
        
        _buttons.AddRange(addSideBtn, removeSideBtn, rotateBtn, resetRotateBtn);
        spriteBatch.Camera = _camera;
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

        if (Mouse.IsPressed(MouseButtons.Left))
        {
            foreach (var button in _buttons)
            {
                button.MouseClicked(Mouse);
            }
        }
    }

    protected override void Render(double deltaTime)
    {
        GraphicsDevice.ClearScreen();
        
        spriteBatch.Start();
        /*spriteBatch.DrawTexture(_playerPosition, tree, new Vector2(300, 300), Color.White);
        //spriteBatch.DrawTexture(_playerPosition, tree, new Vector2(350, 250), new Rect(0, 100, 0, 100), Color.GreenYellow);
        //spriteBatch.DrawRect(new Vector2Int(0, GraphicsDevice.FramebufferSize.Y - 100), new Vector2Int(GraphicsDevice.FramebufferSize.X, 100), Color.Green);
        
        spriteBatch.DrawPolygon(new Vector2(400, 300), 35, sides, rotation, Color.ForestGreen);

        foreach (var button in _buttons)
        {
            button.Draw(spriteBatch);
        }*/
        Font.DrawText(spriteBatch, "Text123!", Vector2.Zero, 100, Vector2.Zero, Color.White);
        
        spriteBatch.End(true);
    }
}