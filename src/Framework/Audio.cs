using System.Collections.Concurrent;
using Concentus;
using Concentus.Oggfile;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;

namespace Rozwojowa_Uprawa.src.Framework
{
    public enum AudioBus { Music, Sfx, Voice }

    public static class Audio
    {
        // everything is converted to this once, at load time
        private static readonly WaveFormat Format = WaveFormat.CreateIeeeFloatWaveFormat(48000, 2);

        private sealed record Bus(MixingSampleProvider Mixer, VolumeSampleProvider Volume);

        private static readonly Dictionary<AudioBus, Bus> buses = new();
        private static readonly ConcurrentDictionary<string, float[]> cache = new();
        private static VolumeSampleProvider masterVolume = null!;
        private static WaveOutEvent? output;

        private static string Dir => Path.Combine(AppContext.BaseDirectory, "Resources", "sounds");

        private static int masterPercent = 100;
        private static bool muted;
        public static void Init()
        {
            if (output != null) return;

            var master = new MixingSampleProvider(Format) { ReadFully = true }; // never "ends"
            foreach (var id in Enum.GetValues<AudioBus>())
            {
                var mixer = new MixingSampleProvider(Format) { ReadFully = true };
                var vol = new VolumeSampleProvider(mixer);
                master.AddMixerInput(vol);
                buses[id] = new Bus(mixer, vol);
            }
            masterVolume = new VolumeSampleProvider(master);

            output = new WaveOutEvent { DesiredLatency = 80 };
            output.Init(masterVolume);
            output.Play();
        }

        public static void Shutdown()
        {
            output?.Dispose();
            output = null;
        }

        // ---------- volume (0..100, matches a TrackBar) ----------

        public static void SetMasterVolume(int percent) { masterPercent = percent; UpdateMaster(); }
        public static void SetMuted(bool value) { muted = value; UpdateMaster(); }
        public static void SetVolume(AudioBus bus, int percent) => buses[bus].Volume.Volume = percent / 100f;
        private static void UpdateMaster() => masterVolume.Volume = muted ? 0f : masterPercent / 100f;

        // ---------- playback ----------

        // name = path relative to Resources/sounds, e.g. "sfx/click.opus"
        public static void Play(AudioBus bus, string name, float volume = 1f, bool loop = false)
        {
            if (output == null) return;
            var data = GetSamples(name);
            if (data.Length == 0) return;

            ISampleProvider src = new CachedSoundProvider(data, loop);
            if (volume != 1f) src = new VolumeSampleProvider(src) { Volume = volume };
            buses[bus].Mixer.AddMixerInput(src);
        }

        public static void StopAll(AudioBus bus) => buses[bus].Mixer.RemoveAllMixerInputs();

        // decodes on a background thread, then starts playback back on the caller's (UI) thread
        public static async Task PlayMusicAsync(string name, float volume = 1f)
        {
            await Task.Run(() => GetSamples(name)); // heavy part, off the UI thread
            PlayMusic(name, volume);                // cache hit now, so this is instant
        }

        // Music: one track at a time
        public static void PlayMusic(string name, float volume = 1f)
        {
            StopAll(AudioBus.Music);
            Play(AudioBus.Music, name, volume, loop: true);
        }

        // ---------- loading ----------

        private static float[] GetSamples(string name)
        {
            if (cache.TryGetValue(name, out var cached)) return cached;

            var path = Path.Combine(Dir, name);
            float[] data = Array.Empty<float>();
            try
            {
                if (File.Exists(path))
                    data = path.EndsWith(".opus", StringComparison.OrdinalIgnoreCase)
                        ? DecodeOpus(path)
                        : DecodeWithNAudio(path); // wav, mp3, etc.
                else
                    System.Diagnostics.Debug.WriteLine($"Missing sound: {path}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Bad sound {path}: {ex.Message}");
            }
            return cache[name] = data;
        }

        private static float[] DecodeOpus(string path)
        {
            using var fs = File.OpenRead(path);
            var decoder = OpusCodecFactory.CreateDecoder(48000, 2); // always outputs 48 kHz stereo
            var ogg = new OpusOggReadStream(decoder, fs);

            var samples = new List<float>();
            while (ogg.HasNextPacket)
            {
                short[]? pcm = ogg.DecodeNextPacket();
                if (pcm == null) continue;
                foreach (var s in pcm) samples.Add(s / 32768f);
            }
            return samples.ToArray();
        }

        private static float[] DecodeWithNAudio(string path)
        {
            using var reader = new AudioFileReader(path); // gives float samples
            ISampleProvider p = reader;
            if (p.WaveFormat.Channels == 1) p = new MonoToStereoSampleProvider(p);
            if (p.WaveFormat.SampleRate != Format.SampleRate)
                p = new WdlResamplingSampleProvider(p, Format.SampleRate);

            var samples = new List<float>();
            var buf = new float[48000 * 2];
            int n;
            while ((n = p.Read(buf, 0, buf.Length)) > 0)
                for (int i = 0; i < n; i++) samples.Add(buf[i]);
            return samples.ToArray();
        }

        // plays a float[] from memory; many of these can share one array
        private sealed class CachedSoundProvider : ISampleProvider
        {
            private readonly float[] data;
            private readonly bool loop;
            private int pos;

            public CachedSoundProvider(float[] data, bool loop) { this.data = data; this.loop = loop; }
            public WaveFormat WaveFormat => Format;

            public int Read(float[] buffer, int offset, int count)
            {
                int written = 0;
                while (written < count)
                {
                    int n = Math.Min(count - written, data.Length - pos);
                    Array.Copy(data, pos, buffer, offset + written, n);
                    pos += n;
                    written += n;
                    if (pos >= data.Length)
                    {
                        if (!loop) break; // returns less than asked -> mixer removes it
                        pos = 0;
                    }
                }
                return written;
            }
        }
    }
}