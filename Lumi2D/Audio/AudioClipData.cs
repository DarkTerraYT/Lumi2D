using System;
using System.Collections.Generic;
using System.Text;

namespace Lumi2D.Audio
{
    /// <summary>
    /// Stores all data related to an audio clip.
    /// </summary>
    public ref struct AudioClipData
    {
        /// <summary>
        /// Audio data in float PCM
        /// </summary>
        public ReadOnlySpan<float> Data;
        /// <summary>
        /// The sample rate of the audio
        /// </summary>
        public int SampleRate;
        /// <summary>
        /// How many channels the audio clip has
        /// </summary>
        public int Channels;

        /// <summary>
        /// </summary>
        public AudioClipData(ReadOnlySpan<float> data, int sampleRate, int channels)
        {
            Data = data;
            SampleRate = sampleRate;
            Channels = channels;
        }
    }
}
