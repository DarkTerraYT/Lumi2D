using Lumi2D.Audio;
using Lumi2D.Core;
using Lumi2D.Core.Enums;
using Lumi2D.Core.Math;
using Lumi2D.Core.Resources;
using Lumi2D.Resources;
using Lumi2D.Text;
using System.Drawing;

namespace ExampleGame;

public class Game(WindowInfo windowInfo) : GameWindow(windowInfo, new GameInfo(true))
{
    private SpriteBatch spriteBatch;
    private Texture2D tree;
    private Texture2D? lumi2D;

    Vector2Double _playerPosition = new(300, 200);
    
    private List<Button> _buttons = new();

    private Font Font;
    
    private int sides = 3;
    private float rotation = 0;
    
    private Camera2D _camera = new Camera2D();

    private AudioSource? _source;
    private AudioSource? _voiceSource;
    private AudioSource? _musicSource;
    private AudioClip? _clip;
    private AudioClip? _music;

    private AudioClip _voice;
    private InputDevice _mic;

    private Lumi2DPackageFile? _package;

    private short[] _micBuffer = new short[InputDevice.SampleRate * 2];
    private float _hearTime = -1;

    protected override void Initialize()
    {
        _package = Lumi2DPackageFile.Read("resources/res.l2dp");
        if (_package != null && _package.TryGetBytes("lumi2d.png", out byte[]? bytes))
        {
            lumi2D = new Texture2D(GraphicsDevice, bytes);
        }

        // create a new sprite batch
        spriteBatch = new SpriteBatch(GraphicsDevice);
        // Make the background of our scene cornflower blue
        GraphicsDevice.SetClearColor(Color.CornflowerBlue);
        // use MSAA on the edges of quads
        GraphicsDevice.UseMultisampling = true;
        // Load our tree image from the Assets/tree.png file
        tree = Texture2D.FromFile(GraphicsDevice, "resources/tree.png");
        // Use nearest sampling
        tree.Sampler = Sampler.PixelDefault;

        // Audio initialization. Audio Device may be null so we check for that.
        if (AudioDevice != null)
        {
            _source = new AudioSource(AudioDevice); // creates an audio source we can use to play audio. Each audio source can only play one audio clip at a time.
            _musicSource = new AudioSource(AudioDevice);
            _voiceSource = new AudioSource(AudioDevice);
            _clip = AudioClip.LoadFromFile(AudioDevice, "resources/pop.wav"); // this creates a statically loaded audio clip. Recommended for short sound effects
            _voice = new AudioClip(AudioDevice, [], (int)InputDevice.SampleRate, 1);
            _mic = new InputDevice(AudioDevice);
            _music = new AudioClip(AudioDevice, "resources/music.ogg"); // this creates a streamed audio clip. Recommended for larger audio files such as music to reduce memory cost and loading times.
            _musicSource.RelativePosition = true; // stops our music from panning
            _mic.Mute(); // Stops receiving input from the mic
            // Make our pop sound spatial
            _source.ReferenceDistance = 32; // The 
            _source.MaxDistance = 200;
            _source.RolloffFactor = 1;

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
        Vector2Double playerVelocity = Vector2.Zero;
        if (Keyboard.IsDown(Keys.A))
        {
            playerVelocity.X -= 1;
        }
        if (Keyboard.IsDown(Keys.D))
        {
            playerVelocity.X += 1;
        }
        if (Keyboard.IsDown(Keys.W))
        {
            playerVelocity.Y -= 1;
        }
        if (Keyboard.IsDown(Keys.S))
        {
            playerVelocity.Y += 1;
        }

        playerVelocity = playerVelocity.Normalized() * 100 * deltaTime;
        _playerPosition += playerVelocity;
        AudioDevice?.Listener.Velocity = playerVelocity;
        AudioDevice?.Listener.Position = _playerPosition;

        // check for mouse input
        if (Mouse.IsPressed(MouseButtons.Left))
        {
            foreach (var button in _buttons)
            {
                button.MouseClicked(Mouse);
            }
        }

        if (Keyboard.IsDown(Keys.Z))
        {
            _camera.Zoom += (float)deltaTime;
        }
        if (Keyboard.IsDown(Keys.U))
        {
            _camera.Zoom -= (float)deltaTime;
        }

        // If the audio device is null then all audio things are null
        if (AudioDevice != null)
        {
            if (Keyboard.IsDown(Keys.H))
            {
                // record input audio
                _mic?.Unmute();
                _hearTime = Time;
            }
            if (_hearTime != -1)
            {
                // if it's been 0.5 seconds
                if (Time - _hearTime > 0.5f)
                {
                    // mute microphone (stop receiving input)
                    _mic.Mute();
                    // read the data into our buffer
                    int n = _mic.Read(_micBuffer.AsSpan());
                    // stop the source to allow us to update our audio clip
                    _voiceSource!.Stop();
                    // set the data of the clip to our input data
                    _voice.SetData(_micBuffer.AsSpan(0, n), (int)InputDevice.SampleRate);
                    // play the source again so we can hear
                    _voiceSource!.Play(_voice);
                    // stop this from running infinitely
                    _hearTime = -1;
                }
            }
        }
    }

    protected override void Render(double deltaTime)
    {
        // Clears the screen to the clear color set with GraphicsDevice.SetClearColor(Color)
        GraphicsDevice.ClearScreen();
        
        // Tells the sprite batch to prepare to batch new sprites
        spriteBatch.Start();

        if (lumi2D != null)
        {
            spriteBatch.DrawTexture(GraphicsDevice.FramebufferSize / 2 - lumi2D.Size / 2, lumi2D, Color.White);
        }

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