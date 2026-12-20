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
        // create a new sprite batch
        spriteBatch = new SpriteBatch(GraphicsDevice);
        // Make the background of our scene cornflower blue
        GraphicsDevice.SetClearColor(Color.CornflowerBlue);
        // use MSAA on the edges of quads
        GraphicsDevice.UseMultisampling = true;
        // Load our tree image from the Assets/tree.png file
        tree = Texture2D.FromFile(GraphicsDevice, "Assets/tree.png");
        // Use nearest sampling
        tree.Sampler = Sampler.PixelDefault;

        // Audio initialization. Audio Device may be null so we check for that.
        if (AudioDevice != null)
        {
            _source = new AudioSource(AudioDevice); // creates an audio source we can use to play audio. Each audio source can only play one audio clip at a time.
            _musicSource = new AudioSource(AudioDevice);
            _clip = AudioClip.LoadFromFile(AudioDevice, "Assets/pop.wav"); // this creates a statically loaded audio clip. Recommended for short sound effects
            _music = new AudioClip(AudioDevice, "Assets/music.mp3"); // this creates a streamed audio clip. Recommended for larger audio files such as music to reduce memory cost and loading times.

            // makes the music loop forever
            _musicSource.Loop = true;
            // starts playing the streamed audio clip
            _musicSource.Play(_music);
        }

        // Gets the default font (roboto) that's embedded in the Lumi2D dll
        // You can provide your own font files (provided they are generated with https://github.com/Chlumsky/msdf-atlas-gen) using the constructor.
        // Use MdsfFont for msdf atlases, SdfFont for sdf atlases and Font for regular sprite font atlases
        Font = Font.DefaultMSDF(GraphicsDevice);
        
        // button is a class created in this example game project (not included in Lumi2D) that checks if the mouse clicked inside of it and draws a rectangle where the button is
        // if the mouse was inside of the button when it was clicked then the Clicked action is invoked
        var playSoundBtn = new Button { Color = Color.White, Position = new Vector2(0, 0), Size = new Vector2(50, 50) };
        // subscribe to the clicked action to do something when the mouse clicks the button
        playSoundBtn.Clicked += () =>
        {
            // play the sound clip we loaded earlier if it isn't null
            _source?.Play(_clip!);
        };
        
        _buttons.Add(playSoundBtn);
        // set the camera of the sprite batch to ours
        // the camera can zoom, rotate and move the view
        // it can also change the screen origin (where 0, 0 is) and the height of the world.
        // by default the height is the height of the framebuffer. If you change it to a constant value then drawn sprites will scale to fit the framebuffer based on their size.
        spriteBatch.Camera = _camera;
    }

    protected override void Update(double deltaTime)
    {
        // Check for keyboard input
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

        // check for mouse input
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
        // Clears the screen to the clear color set with GraphicsDevice.SetClearColor(Color)
        GraphicsDevice.ClearScreen();
        
        // Tells the sprite batch to prepare to batch new sprites
        spriteBatch.Start();
        // draw our tree texture with the top left corner at _playerPosition that's 300x300 pixels in size and is tinted white
        spriteBatch.DrawTexture(_playerPosition, tree, new Vector2(300, 300), Color.White);

        // Draws the text "hello" using the font loaded earlier.
        Font.DrawText(spriteBatch, "hello", new Vector2(0, 100), 25, Vector2.Zero, Color.White);

        // draw each of our buttons
        foreach (var button in _buttons)
        {
            button.Draw(spriteBatch);
        }
        
        // commits all of the batches and draws them. If false was passed it would not draw them.
        spriteBatch.End(true);
    }
}