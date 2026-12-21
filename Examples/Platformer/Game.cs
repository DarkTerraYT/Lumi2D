using Lumi2D.Audio;
using Lumi2D.Core;
using Lumi2D.Core.Enums;
using Lumi2D.Core.Extensions;
using Lumi2D.Core.Math;
using Lumi2D.Core.Resources;
using Silk.NET.OpenAL;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace Platformer
{
    public class Game : GameWindow
    {
        public Game(GameWindowOptions options) : base(options) { }

        private SpriteBatch _spriteBatch;
        private Texture2D _playerTexture;
        private Texture2D _worldTexture;
        private Texture2D _backgroundTexture;

        private SpriteAnimator _animator = new SpriteAnimator();
        private Vector2 _position = new Vector2(0, 3.65625f);
        private Vector2 _velocity = new Vector2(0, 0);
        private Rect _sampleRect;

        private float _lastVelocityY = 0;

        private bool _flip = false;

        private AudioClip[] _stepSfx = new AudioClip[4];
        private AudioClip _landSfx;
        private AudioClip _jumpSfx;
        private AudioClip _music;

        private AudioSource _audioSource;
        private AudioSource _musicSource;

        private float _stepEndedTime = -1;

        private Camera2D _camera = new Camera2D()
        {
            OrthographicHeight = 5,
        };

        private const float Gravity = 4.404f; // 1 unit = 2 meters, gravity = 9.807 m/s²

        protected override void Initialize()
        {
            SetIcon("resources/icon.png");
            GraphicsDevice.SetClearColor(Color.CornflowerBlue);
            _spriteBatch = new SpriteBatch(GraphicsDevice)
            {
                Camera = _camera
            };
            _playerTexture = Texture2D.FromFile(GraphicsDevice, "resources/player.png");
            _playerTexture.Sampler = Sampler.PixelDefault;
            _worldTexture = Texture2D.FromFile(GraphicsDevice, "resources/map.png");
            _worldTexture.Sampler = Sampler.PixelDefault;
            _backgroundTexture = Texture2D.FromFile(GraphicsDevice, "resources/background.png");
            _backgroundTexture.Sampler = Sampler.PixelDefault;

            _animator.AnimationByName.Add("run", SpriteAnimation.Generate(12, true, 0, 32, 32, 32, 8));
            _animator.AnimationByName.Add("idle", SpriteAnimation.Generate(12, true, 0, 0, 32, 32, 6));
            _animator.AnimationByName.Add("fall", SpriteAnimation.Generate(12, true, 0, 160, 32, 32, 6));
            _animator.AnimationByName.Add("jump", SpriteAnimation.Generate(12, true, 0, 128, 32, 32, 6));

            if (AudioDevice != null)
            {
                _stepSfx[0] = AudioClip.LoadFromFile(AudioDevice, "resources/step_1.wav");
                _stepSfx[1] = AudioClip.LoadFromFile(AudioDevice, "resources/step_2.wav");
                _stepSfx[2] = AudioClip.LoadFromFile(AudioDevice, "resources/step_3.wav");
                _stepSfx[3] = AudioClip.LoadFromFile(AudioDevice, "resources/step_4.wav");
                _landSfx = AudioClip.LoadFromFile(AudioDevice, "resources/land.wav");
                _jumpSfx = AudioClip.LoadFromFile(AudioDevice, "resources/jump.wav");
                _music = new AudioClip(AudioDevice, "resources/music.ogg");
                _audioSource = new AudioSource(AudioDevice);
                _musicSource = new AudioSource(AudioDevice)
                {
                    Loop = true
                };
                _musicSource.Play(_music);
            }
        }

        public override void Cleanup()
        {
        }

        private static float Lerp(float a, float b, float t)
        {
            return a + (b - a) * t;
        }

        protected override void Update(double deltaTime)
        {
            _velocity.X = Lerp(_velocity.X, 0, (float)deltaTime * 5);
            if (Math.Abs(_velocity.X) < 0.05f)
            {
                _velocity.X = 0;
            }

            if (Keyboard.IsDown(Keys.D))
            {
                _velocity.X = 1;
            }
            if (Keyboard.IsDown(Keys.A))
            {
                _velocity.X = -1;
            }
            if (_position.Y >= 3.65625f)
            {
                _velocity.Y = 0;
                if (Keyboard.IsDown(Keys.Space))
                {
                    _velocity.Y = -2.71f;
                    _audioSource?.Play(_jumpSfx);
                }
            }
            _velocity.Y += Gravity * (float)deltaTime;

            _position += _velocity * (float)deltaTime * 3;

            if (_position.Y >= 3.65625f)
            {
                _velocity.Y = 0f;

                if (_lastVelocityY != 0)
                {
                    _audioSource?.Play(_landSfx);
                }
                _position.Y = 3.65625f;
            }
            _lastVelocityY = _velocity.Y;

            if (_velocity.Y != 0)
            {
                if (_velocity.Y < 0)
                {
                    if (_animator.CurrentAnimationName != "jump")
                    {
                        _animator.Play("jump");
                    }
                }
                else if (_animator.CurrentAnimationName != "fall")
                {
                    _animator.Play("fall");
                }
            }
            else if (_velocity.X != 0)
            {
                if (_animator.CurrentAnimationName != "run")
                {
                    _animator.Play("run");
                }
                _flip = _velocity.X < 0;
                int state = 0;
                AudioDevice?.AL.GetSourceProperty(_audioSource!.NativeHandle, GetSourceInteger.SourceState, out state);
                if (state is (int)SourceState.Stopped or (int)SourceState.Initial && _stepEndedTime == -1)
                {
                    _stepEndedTime = Time;
                }
                if (_stepEndedTime != -1 && Time - _stepEndedTime > 0.15f)
                {
                    _audioSource?.Play(_stepSfx[Random.Shared.Next(0, 4)]);
                    _stepEndedTime = -1;
                }
            }
            else
            {
                if (_animator.CurrentAnimationName != "idle")
                {
                    _animator.Play("idle");
                }
            }
            _sampleRect = _animator.Update((float)deltaTime) ?? new Rect(Vector2.Zero, _playerTexture.Size);
        }

        protected override void Render(double deltaTime)
        {
            GraphicsDevice.ClearScreen();
            _spriteBatch.Start();
            float worldWidth = (GraphicsDevice.FramebufferSize.X / GraphicsDevice.FramebufferSize.Y) * _camera.OrthographicHeight.GetValueOrDefault(1);
            float backgroundAspect = (float)_worldTexture.Width / _worldTexture.Height / 2;
            var size = new Vector2(_camera.OrthographicHeight.GetValueOrDefault(GraphicsDevice.FramebufferSize.Y) * backgroundAspect, _camera.OrthographicHeight.GetValueOrDefault(GraphicsDevice.FramebufferSize.Y));
            _spriteBatch.DrawTexture(Vector2.Zero, _backgroundTexture, size, Color.White);
            _spriteBatch.DrawTexture(new Rect(new Vector2(-worldWidth / 2, 0), new Vector2(20, 5)), _worldTexture, new Rect(Vector2.Zero, _worldTexture.Size), Color.White);
            _spriteBatch.DrawTexture(_flip ? new Rect(_position.X + 0.5f, _position.X - 0.5f, _position.Y - 0.5f, _position.Y + 0.5f) : new Rect(_position - 0.5f, Vector2.One), _playerTexture, _sampleRect, Color.White);
            _spriteBatch.End(true);
        }
    }
}
