using Lumi2D.Core;
using Lumi2D.Core.Math;
using Silk.NET.OpenAL;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lumi2D.Audio
{
    /// <summary>
    /// Plays audio clips
    /// </summary>
    public sealed class AudioSource : IDisposable
    {
        /// <summary>
        /// The current audio clip playing.
        /// </summary>
        public AudioClip? Clip { get; private set; }

        private AudioStream? _stream;

        private uint _attachedClip = 0;

        internal readonly uint Handle;

        /// <summary>
        /// Advanced: The handle of the OpenAL source. Changing source state diretly can break the engine's internal assumptions.
        /// </summary>
        public uint NativeHandle => Handle;

        /// <summary>
        /// The current playback time of the clip in seconds. Always 0 if <see cref="Clip"/> is null.
        /// </summary>
        public float Time
        {
            get => Clip == null ? 0 : Clip.Stream ?  _stream?.Time ?? 0 : GetFloat(SourceFloat.SecOffset);
            set
            {
                if (Clip != null)
                {
                    _device.AL.SetSourceProperty(Handle, SourceFloat.SecOffset, value);
                }
            }
        }

        /// <summary>
        /// If this audio source was already disposed.
        /// </summary>
        public bool Disposed { get; private set; }


        private AudioDevice _device;

        /// <summary>
        /// The volume this audio source plays at. 0 is muted, 1 is unchanged, each division of two is -6db, each multiple of 2 is +6db. 1 by defualt. Affects only this audio source.
        /// </summary>
        /// <exception cref="ObjectDisposedException">If this or the audio device is disposed</exception>
        public float Volume
        {
            get;
            set
            {
                field = value;
                if (Disposed)
                {
                    throw new ObjectDisposedException("Audio Source");
                }
                if (_device.Disposed)
                {
                    throw new ObjectDisposedException("device");
                }
                _device.AL.SetSourceProperty(Handle, SourceFloat.Gain, Volume);
            }
        } = 1;
        /// <summary>
        /// The velocity of this audio source. Important for the doppler effect. This value is in world units (which by default is 1 unit = 1 pixel, but <see cref="Camera2D.OrthographicHeight"/> changes this). 0,0 by default
        /// </summary>
        /// <exception cref="ObjectDisposedException">If this or the audio device is disposed</exception>
        public Vector2 Velocity
        {
            get;
            set
            {
                field = value;
                if (Disposed)
                {
                    throw new ObjectDisposedException("Audio Source");
                }
                if (_device.Disposed)
                {
                    throw new ObjectDisposedException("device");
                }
                _device.AL.SetSourceProperty(Handle, SourceVector3.Velocity, value.X, value.Y, 0);
            }
        }
        /// <summary>
        /// The position of this audio source. Important for spatial audio. Stereo audio clips will not pan but will still have attenuation. This value is in world units (which by default is 1 unit = 1 pixel, but <see cref="Camera2D.OrthographicHeight"/> changes this). 0,0 by default 
        /// </summary>
        /// <exception cref="ObjectDisposedException">If this or the audio device is disposed</exception>
        public Vector2 Position
        {
            get;
            set
            {
                field = value;
                if (Disposed)
                {
                    throw new ObjectDisposedException("Audio Source");
                }
                if (_device.Disposed)
                {
                    throw new ObjectDisposedException("device");
                }
                _device.AL.SetSourceProperty(Handle, SourceVector3.Position, value.X, value.Y, 0);
            }
        }

        /// <summary>
        /// If this audio source's position is relative to the listener.
        /// </summary>
        /// <exception cref="ObjectDisposedException">If this or the audio device is disposed</exception>
        public bool RelativePosition
        {
            get;
            set
            {
                field = value;
                if (Disposed)
                {
                    throw new ObjectDisposedException("Audio Source");
                }
                if (_device.Disposed)
                {
                    throw new ObjectDisposedException("device");
                }
                _device.AL.SetSourceProperty(Handle, SourceBoolean.SourceRelative, value);
            }
        }

        /// <summary>
        /// Controls how quickly sound from this audio source attenuates (fades), higher value faster attenuation. This is a unitless multiplier. 0 means no attenuation. 0 by default.
        /// </summary>
        /// <exception cref="ObjectDisposedException">If this or the audio device is disposed</exception>
        public float RolloffFactor
        {
            get;
            set
            {
                field = value;
                if (Disposed)
                {
                    throw new ObjectDisposedException("Audio Source");
                }
                if (_device.Disposed)
                {
                    throw new ObjectDisposedException("device");
                }
                _device.AL.SetSourceProperty(Handle, SourceFloat.RolloffFactor, value);
            }
        } = 0;

        /// <summary>
        /// How far away the audio will have max volume for. This value is in world units (which by default is 1 unit = 1 pixel, but <see cref="Camera2D.OrthographicHeight"/> changes this)
        /// </summary>
        /// <exception cref="ObjectDisposedException">If this or the audio device is disposed</exception>
        public float ReferenceDistance
        {
            get;
            set
            {
                field = value;
                if (Disposed)
                {
                    throw new ObjectDisposedException("Audio Source");
                }
                if (_device.Disposed)
                {
                    throw new ObjectDisposedException("device");
                }
                _device.AL.SetSourceProperty(Handle, SourceFloat.ReferenceDistance, value);
            }
        } = 0;

        /// <summary>
        /// The maximum distance the clip can be heard from. Beyond this distance it's silent. This value is in world units (which by default is 1 unit = 1 pixel, but <see cref="Camera2D.OrthographicHeight"/> changes this)
        /// </summary>
        /// <exception cref="ObjectDisposedException">If this or the audio device is disposed</exception>
        public float MaxDistance
        {
            get;
            set
            {
                field = value;
                if (Disposed)
                {
                    throw new ObjectDisposedException("Audio Source");
                }
                if (_device.Disposed)
                {
                    throw new ObjectDisposedException("device");
                }
                _device.AL.SetSourceProperty(Handle, SourceFloat.MaxDistance, value);
            }
        } = 0;

        /// <summary>
        /// Whether or not to loop audio coming from this audio source. False by default.
        /// </summary>
        /// <exception cref="ObjectDisposedException">If this or the audio device is disposed</exception>
        public bool Loop
        {
            get;
            set
            {
                field = value;
                if (Disposed)
                {
                    throw new ObjectDisposedException("Audio Source");
                }
                if (_device.Disposed)
                {
                    throw new ObjectDisposedException("device");
                }
                if (_stream != null)
                {
                    _stream.Loop = value;
                }
                else
                {
                    _device.AL.SetSourceProperty(Handle, SourceBoolean.Looping, value);
                }
            }
        }

        /// <summary>
        /// The cone's inner and outer angle. X = inner angle Y = outer angle. 0-360 degrees.
        /// </summary>
        /// <exception cref="ObjectDisposedException">If this or the audio device is disposed</exception>
        public Vector2 Angle
        {
            get;
            set
            {
                field = value;
                if (Disposed)
                {
                    throw new ObjectDisposedException("Audio Source");
                }
                if (_device.Disposed)
                {
                    throw new ObjectDisposedException("device");
                }
                _device.AL.SetSourceProperty(Handle, SourceFloat.ConeInnerAngle, value.X);
                _device.AL.SetSourceProperty(Handle, SourceFloat.ConeOuterAngle, value.Y);
            }
        }

        /// <summary>
        /// Creates an audio source
        /// </summary>
        /// <param name="device">The audio device</param>
        /// <exception cref="ObjectDisposedException">If the audio device is disposed</exception>
        public AudioSource(AudioDevice device)
        {
            if (device.Disposed)
            {
                throw new ObjectDisposedException("device");
            }
            _device = device;
            Handle = _device.AL.GenSource();
            _device.AL.SetSourceProperty(Handle, SourceFloat.RolloffFactor, 0);
        }

        private float GetFloat(SourceFloat source)
        {
            if (Disposed)
            {
                throw new ObjectDisposedException("Audio Source");
            }
            if (_device.Disposed)
            {
                throw new ObjectDisposedException("device");
            }
            _device.AL.GetSourceProperty(Handle, source, out float v);
            return v;
        }

        private void ReleaseStream()
        {
            if (_stream == null) return;
            _device.RemoveStream(_stream);
            _stream.Dispose();
            _stream = null;
            _device.AL.SetSourceProperty(Handle, SourceInteger.Buffer, 0);
            _attachedClip = 0;
        }

        /// <summary>
        /// Plays the audio clip at the provided time
        /// </summary>
        /// <param name="clip">The audio clip to play</param>
        /// <param name="time">The time to start playing at (seconds)</param>
        /// <exception cref="ObjectDisposedException">If this or the audio device is disposed</exception>
        public void Play(AudioClip clip, float time = 0)
        {
            if (Disposed)
            {
                throw new ObjectDisposedException("Audio Source");
            }
            if (clip.Disposed)
            {
                throw new ObjectDisposedException("clip");
            }
            if (_device.Disposed)
            {
                throw new ObjectDisposedException("device");
            }
            Clip = clip;
            ReleaseStream();
            _device.AL.SourceStop(Handle);

            if (clip.Stream)
            {
                _device.AL.SetSourceProperty(Handle, SourceInteger.Buffer, 0);
                _device.AL.SetSourceProperty(Handle, SourceBoolean.Looping, false);
                _attachedClip = 0;

                _stream = clip.OpenStream(Handle);
                _stream.Loop = Loop;
                _stream.Restart((long)(time * _stream.SampleRate));
                _device.AddStream(_stream);
                return;
            }
            _device.AL.SetSourceProperty(Handle, SourceBoolean.Looping, Loop);
            if (_attachedClip != clip.Handle)
            {
                _device.AL.SetSourceProperty(Handle, SourceInteger.Buffer, clip.Handle);
                _attachedClip = clip.Handle;
            }
            Play(time);
        }
        /// <summary>
        /// Starts playing the audio clip at the provided time. Nothing happens if no clip is bound.
        /// </summary>
        /// <exception cref="ObjectDisposedException">If this or the audio device is disposed</exception>
        public void Play(float time = 0)
        {
            if (Clip is { Stream: true })
            {
                Play(Clip, time);
                return;
            }

            if (Disposed)
            {
                throw new ObjectDisposedException("Audio Source");
            }
            if (_device.Disposed)
            {
                throw new ObjectDisposedException("device");
            }

            if (Clip != null && _attachedClip != Clip.Handle)
            {
                _device.AL.SourceStop(Handle);
                _device.AL.SetSourceProperty(Handle, SourceInteger.Buffer, Clip.Handle);
                _attachedClip = Clip.Handle;
            }

            _device.AL.SetSourceProperty(Handle, Silk.NET.OpenAL.SourceFloat.SecOffset, time);
            _device.AL.SourcePlay(Handle);
        }

        /// <summary>
        /// Pauses the audio source
        /// </summary>
        /// <exception cref="ObjectDisposedException">If this or the audio device is disposed</exception>
        public void Pause()
        {
            if (Disposed)
            {
                throw new ObjectDisposedException("Audio Source");
            }
            if (_device.Disposed)
            {
                throw new ObjectDisposedException("device");
            }
            _device.AL.SourcePause(Handle);
        }

        ///<summary>
        /// Stops this audio source. Use <see cref="Pause"/> if you'd like to replay it from the current time location.
        /// </summary>
        /// <exception cref="ObjectDisposedException">If this or the audio device is disposed</exception>
        public void Stop()
        {
            if (Disposed)
            {
                throw new ObjectDisposedException("Audio Source");
            }
            if (_device.Disposed)
            {
                throw new ObjectDisposedException("device");
            }
            ReleaseStream();
            _device.AL.SourceStop(Handle);
        }

        /// <summary>
        /// Continues playing the clip at the original time
        /// </summary>
        /// <exception cref="ObjectDisposedException">If this or the audio device is disposed</exception>
        public void Unpause()
        {
            if (Disposed)
            {
                throw new ObjectDisposedException("Audio Source");
            }
            if (_device.Disposed)
            {
                throw new ObjectDisposedException("device");
            }
            _device.AL.SourcePlay(Handle);
        }

        /// <inheritdoc/>
        /// <exception cref="ObjectDisposedException">If the audio device is disposed</exception>
        public void Dispose()
        {
            if (Disposed)
            {
                return;
            }
            if (_device.Disposed)
            {
                throw new ObjectDisposedException("device");
            }
            ReleaseStream();
            _device.AL.DeleteSource(Handle);
            Disposed = true;
            GC.SuppressFinalize(this);
        }
    }
}
