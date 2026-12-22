using Lumi2D.Core.Math;
using Silk.NET.OpenAL;

namespace Lumi2D.Audio
{
    /// <summary>
    /// Provides an audio listener.
    /// </summary>
    public sealed class AudioListener
    {
        private static AudioListener? Current;

        /// <summary>
        /// The position of this listener. Important for spatial audio.
        /// </summary>
        /// <exception cref="ObjectDisposedException">If the audio device is disposed</exception>
        public Vector2 Position 
        { 
            get; 
            set
            {
                field = value;
                if (Current == this)
                {
                    if (_device.Disposed)
                    {
                        throw new ObjectDisposedException("device");
                    }
                    _device.AL.SetListenerProperty(ListenerVector3.Position, value.X, value.Y, 0);
                }
            } 
        }

        /// <summary>
        /// The velocity of this listener. Important for the doppler effect.
        /// </summary>
        /// <exception cref="ObjectDisposedException">If the audio device is disposed</exception>
        public Vector2 Velocity
        {
            get;
            set
            {
                field = value;
                if (Current == this)
                {
                    if (_device.Disposed)
                    {
                        throw new ObjectDisposedException("device");
                    }
                    _device.AL.SetListenerProperty(ListenerVector3.Velocity, value.X, value.Y, 0);
                }
            }
        }

        /// <summary>
        /// The volume this audio listener hears at. 0 is muted, 1 is unchanged, each division of two is -6db, each multiple of 2 is +6db. 1 by defualt. Affects all audio sources.
        /// </summary>
        /// <exception cref="ObjectDisposedException">If the audio device is disposed</exception>
        public float Volume
        {
            get;
            set
            {
                field = value;
                if (Current == this)
                {
                    if (_device.Disposed)
                    {
                        throw new ObjectDisposedException("device");
                    }
                    _device.AL.SetListenerProperty(ListenerFloat.Gain, value);
                }
            }
        } = 1;

        private AudioDevice _device;
        /// <summary>
        /// Creates an audio listener. 
        /// </summary>
        /// <param name="device">The audio device</param>
        /// <exception cref="ObjectDisposedException">If the audio device is disposed</exception>
        public AudioListener(AudioDevice device)
        {
            if (device.Disposed)
            {
                throw new ObjectDisposedException("device");
            }
            _device = device;
            Current ??= this;
        }

        /// <summary>
        /// Sets this to be the current audio listener.
        /// </summary>
        /// <exception cref="ObjectDisposedException">If the audio device is disposed</exception>
        public void Use()
        {
            if (_device.Disposed)
            {
                throw new ObjectDisposedException("device");
            }
            _device.AL.SetListenerProperty(ListenerFloat.Gain, Volume);
            _device.AL.SetListenerProperty(ListenerVector3.Velocity, Velocity.X, Velocity.Y, 0);
            _device.AL.SetListenerProperty(ListenerVector3.Position, Position.X, Position.Y, 0);
        }
    }
}
