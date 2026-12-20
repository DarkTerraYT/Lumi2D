using System.Drawing;
using Lumi2D.Audio;
using Lumi2D.Core;
using Lumi2D.Core.Enums;
using Lumi2D.Core.Extensions;
using Lumi2D.Core.Math;
using Lumi2D.Core.Resources;
using Lumi2D.Text;

namespace ExampleGame;

public class Game(WindowInfo windowInfo) : GameWindow(windowInfo, new GameInfo(true))
{
    private SpriteBatch spriteBatch;
    private Texture2D tree;
    
    Vector2Double _playerPosition = new(300, 200);
    
    private List<Button> _buttons = new();

    private Font Font;
    
    private int sides = 3;
    private float rotation = 0;
    
    private Camera2D _camera = new Camera2D();

    private AudioSource? _source;
    private AudioSource? _musicSource;
    private AudioClip? _clip;
    private AudioClip? _music;

    protected override void Initialize()
    {
        spriteBatch = new SpriteBatch(GraphicsDevice);
        GraphicsDevice.SetClearColor(Color.CornflowerBlue);
        GraphicsDevice.UseMultisampling = true;
        tree = Texture2D.FromFile(GraphicsDevice, "Assets/tree.png");
        tree.Sampler = Sampler.PixelDefault;

        // Audio initialization. Audio Device may be null so we check for that.
        if (AudioDevice != null)
        {
            _source = new AudioSource(AudioDevice);
            _musicSource = new AudioSource(AudioDevice);
            _clip = AudioClip.LoadFromFile(AudioDevice, "Assets/pop.wav"); // this creates a statically loaded audio clip. Recommended for short sound effects
            _music = new AudioClip(AudioDevice, "Assets/music.ogg"); // this creates a streamed audio clip. Recommended for larger audio files such as music to reduce memory cost and loading times.

            _musicSource.Loop = true;
            _musicSource.Play(_music);
        }


        Font = Font.DefaultMSDF(GraphicsDevice);
        
        var playSoundBtn = new Button { Color = Color.White, Position = new Vector2(0, 0), Size = new Vector2(50, 50) };
        playSoundBtn.Clicked += () =>
        {
            _source?.Play(_clip!);
        };
        
        _buttons.Add(playSoundBtn);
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
        spriteBatch.DrawTexture(_playerPosition, tree, new Vector2(300, 300), Color.White);
        //spriteBatch.DrawTexture(_playerPosition, tree, new Vector2(350, 250), new Rect(0, 100, 0, 100), Color.GreenYellow);
        //spriteBatch.DrawRect(new Vector2Int(0, GraphicsDevice.FramebufferSize.Y - 100), new Vector2Int(GraphicsDevice.FramebufferSize.X, 100), Color.Green);

        foreach (var button in _buttons)
        {
            button.Draw(spriteBatch);
        }
        
        spriteBatch.End(true);
    }
}