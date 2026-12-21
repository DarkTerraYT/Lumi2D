using NAudio.Wave;
using NLayer;
using NVorbis;

namespace Lumi2D.Audio
{
    public sealed partial class AudioClip
    {
        /// <summary>
        /// Loads audio data from a file clip. Only .WAV, .MP3 and .OGG are currently supported.
        /// </summary>
        /// <param name="file">The path to the file</param>
        /// <returns>A ref struct containting audio data</returns>
        /// <exception cref="NotSupportedException">If the passed in file is not .WAV, .MP3 or .OGG</exception>
        /// <exception cref="FileNotFoundException">If the passed in file does not exist</exception>
        public static AudioClipData LoadFileData(string file)
        {
            string ext = Path.GetExtension(file)?.ToLowerInvariant() ?? "none";
            return ext switch
            {
                ".wav" => LoadWAV(file),
                ".mp3" => LoadMP3(file),
                ".ogg" => LoadOGG(file),
                _ => throw new NotSupportedException($"Audio format \"{ext}\" is not supported!")
            };
        }

        /// <summary>
        /// Creates an audio clip from an audio file. Only .WAV, .MP3 and .OGG are currently supported. Note: only mono and stereo audio is supported by OpenAL. 
        /// </summary>
        /// <param name="device">The audio device</param>
        /// <param name="file">The path to the file.</param>
        /// <param name="downmixToMono">Whether to downmix to mono. Recommended for most sounds.</param>
        /// <exception cref="NotSupportedException">If the passed in file is not .WAV, .MP3 or .OGG</exception>
        /// <exception cref="FileNotFoundException">If the passed in file does not exist</exception>
        /// <exception cref="ObjectDisposedException">If device is disposed</exception>
        /// <exception cref="ArgumentException">If audio is not mono/stereo or pcm data is not a whole number of frames.</exception>
        public static AudioClip LoadFromFile(AudioDevice device, string file, bool downmixToMono = true)
        {
            AudioClipData data = LoadFileData(file);
            if (downmixToMono)
            {
                short[] pcm = DownmixToMono(data.Data, data.Channels);
                return new AudioClip(device, pcm, data.SampleRate, 1);
            }
            else
            {
                short[] pcm = new short[data.Data.Length];
                for (int i = 0; i < data.Data.Length; i++)
                {
                    pcm[i] = (short)(Math.Clamp(data.Data[i], -1f, 1f) * 32767f);
                }
                return new AudioClip(device, pcm, data.SampleRate, data.Channels);
            }
        }

        private static List<float> Buffer = [];

        private static AudioClipData LoadWAV(string path)
        {
            using WaveFileReader reader = new WaveFileReader(path);
            ISampleProvider samples = reader.ToSampleProvider();
            int channels = samples.WaveFormat.Channels;
            int rate = samples.WaveFormat.SampleRate;

            int n;
            float[] f = new float[4096 * channels];
            while ((n = samples.Read(f.AsSpan())) > 0)
            {
                Buffer.AddRange(f.AsSpan(0, n));
            }

            float[] pcmFloat = Buffer.ToArray();
            Buffer.Clear();

            return new AudioClipData(pcmFloat.AsSpan(), rate, channels);
        }

        private static AudioClipData LoadMP3(string path)
        {
            using MpegFile file = new MpegFile(path);
            int channels = file.Channels;
            int rate = file.SampleRate;

            float[] f = new float[4096 * file.Channels];
            int n;
            while ((n = file.ReadSamples(f, 0, f.Length)) > 0)
            {
                Buffer.AddRange(f.AsSpan(0, n));
            }
            float[] pcmFloat = Buffer.ToArray();
            Buffer.Clear();

            return new AudioClipData(pcmFloat.AsSpan(), rate, channels);
        }

        private static AudioClipData LoadOGG(string path)
        {
            using VorbisReader reader = new VorbisReader(path);
            int channels = reader.Channels;
            int rate = reader.SampleRate;
            float[] f = new float[4096 * channels];
            int n;
            while ((n = reader.ReadSamples(f, 0, f.Length)) > 0)
            {
                Buffer.AddRange(f.AsSpan(0, n));
            }
            float[] pcmFloat = Buffer.ToArray();
            Buffer.Clear();

            return new AudioClipData(pcmFloat.AsSpan(), rate, channels);
        }

        private static short[] DownmixToMono(ReadOnlySpan<float> data, int channels)
        {
            if (channels < 1)
            {
                throw new ArgumentException(nameof(channels));
            }
            if (data.Length % channels != 0)
            {
                throw new ArgumentException("Length must be a whole number of frames.", nameof(data));
            }

            int frames = data.Length / channels;
            short[] pcm = new short[frames];
            float inv = 1f / channels;

            for (int frame = 0; frame < frames; frame++)
            {
                float sum = 0f;
                int start = frame * channels;
                for (int channel = 0; channel < channels; channel++)
                {
                    sum += data[start + channel];
                }

                pcm[frame] = (short)(Math.Clamp(sum * inv, -1f, 1f) * 32767f);
            }

            return pcm;
        }
    }
}
