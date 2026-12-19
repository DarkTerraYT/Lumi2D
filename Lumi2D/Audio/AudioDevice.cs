using Silk.NET.OpenAL;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lumi2D.Audio
{
    /// <summary>
    /// Creates and internally stores everything necessary for using audio within Lumi2D
    /// </summary>
    public sealed unsafe class AudioDevice : IDisposable
    {
        /// <summary>
        /// Advanced: Provides access to the OpenAL 1.1 API. Any state manually changed using this you own.
        /// </summary>
        public AL AL { get; }
        public ALContext ALC { get; }
        internal Device* Device { get; }
        internal Context* Context { get; }

        private static AudioDevice? _current;

        /// <summary>
        /// The audio listener associated with this device.
        /// </summary>
        public AudioListener Listener { get; }

        /// <summary>
        /// If the audio device was disposed.
        /// </summary>
        public bool Disposed { get; private set; }
        
        /// <summary>
        /// Creates an audio device
        /// </summary>
        public AudioDevice()
        {
            if (_current?.Disposed == false)
            {
                throw new InvalidOperationException("Cannot have multiple active audio devices at once. Please use the one that already exists or dispose of it before making another.");
            }
            _current = this;
            AL = AL.GetApi(true);
            ALC = ALContext.GetApi(true);
            Device = ALC.OpenDevice(null);
            if (Device == null)
            {
                throw new InvalidOperationException("No audio device avaliable");
            }
            Context = ALC.CreateContext(Device, null);
            ALC.MakeContextCurrent(Context);
            Listener = new AudioListener(this);
        }

        /// <inheritdoc/>
        public void Dispose()
        {
            if (Disposed) return;

            ALC.MakeContextCurrent(null);
            ALC.DestroyContext(Context);
            ALC.CloseDevice(Device);
            AL.Dispose();
            ALC.Dispose();
            Disposed = true;
        }
    }
}
