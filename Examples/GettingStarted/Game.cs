using Lumi2D.Core;
using Lumi2D.Core.Extensions;
using Lumi2D.Core.Resources;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace GettingStarted
{
    // This class is where we write all of our game logic. We inherit from GameWindow which is the Lumi2D class that handles windowing, input and graphics.
    public class Game : GameWindow
    {
        // Unless we need to create something here we shouldn't. It's better to create resources in Initialize which runs after the window is created.
        public Game(GameWindowOptions options) : base(options)
        {
            Logger.Info("Hello!");
        }

        // A sprite batch allows us to draw textures to the screen
        private SpriteBatch _spriteBatch;
        // A Texture2D stores a reference to a texture on the GPU and allows us to draw it
        private Texture2D _texture;

        private float _hue = 0;

        // This runs when our window has initialized. This means we have a working GraphicsDevice and AudioDevice if it was requested.
        protected override void Initialize()
        {
            // Make the background of our scene cornflower blue
            GraphicsDevice.SetClearColor(Color.CornflowerBlue);
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            _texture = Texture2D.FromFile(GraphicsDevice, "resources/lumi2d.png"); // Load the lumi2d texture
            _texture.Sampler = Sampler.PixelDefault; // Use nearest sampling
        }

        // This runs when our window has been disposed. Use this to cleanup any resources you have created, any graphics and audio resources are automatically cleaned up by their respective libraries so those do not need to be cleaned up when the window is closed.
        public override void Cleanup()
        {
        }

        // Calls our update logic
        protected override void Update(double deltaTime)
        {
            _hue += (float)(deltaTime * 0.25);
            _hue %= 1; // limit hue between 0 and 1
        }

        // Calls our rendering logic
        protected override void Render(double deltaTime)
        {
            // Clears the screen to the clear color set with GraphicsDevice.SetClearColor
            GraphicsDevice.ClearScreen();

            // Starts batching sprites for drawing. This is required before drawing sprites.
            _spriteBatch.Start();
            // Draws our texture with the size of the texture in the center of the screen and tinted our color
            // GraphicsDevice.FramebufferSize gives us the size in pixels of our current framebuffer. Texture2D.Size is the size of our texture in pixels
            _spriteBatch.DrawTexture(GraphicsDevice.FramebufferSize / 2 - _texture.Size / 2, _texture, ColorFromHue(_hue));
            // Commits all sprites and draws them with the default shaders. Call SpriteBatch.End() and SpriteBatch.Draw() to seperate ending and drawing.
            _spriteBatch.End(true);
        }

        // Simple function that converts a hue to RGB color
        private Color ColorFromHue(float h)
        {
            float r = Math.Abs(h * 6 - 3) - 1;
            float g = 2 - Math.Abs(h * 6 - 2);
            float b = 2 - Math.Abs(h * 6 - 4);

            r = Math.Clamp(r, 0, 1);
            g = Math.Clamp(g, 0, 1);
            b = Math.Clamp(b, 0, 1);

            return Color.FromArgb((byte)(r * 255), (byte)(g * 255), (byte)(b * 255));
        }
    }
}
