using Rozwojowa_Uprawa.src.Framework;
using System.Configuration;

namespace Rozwojowa_Uprawa
{
    public enum WindowMode { Windowed, Fullscreen }

    public sealed record WindowSizeOption(int Width, int Height)
    {
        public Size Size => new(Width, Height);
        public override string ToString() => $"{Width} x {Height}";
    }

    public class WindowSettings
    {
        public static readonly WindowSizeOption[] AllSizes =
        {
        new(800, 600), new(1024, 768), new(1280, 720),
        new(1920, 1080), new(2560, 1440)
    };
        //property getters and setters
        public WindowMode Mode { get; set; } = WindowMode.Windowed;
        public WindowSizeOption Size { get; set; } = AllSizes[2]; // 1280 x 720
        public string Language { get; set; } = "en";
        public int MasterVolume { get; set; } = 100;
        public int MusicVolume { get; set; } = 80;
        public int SfxVolume { get; set; } = 80;
        public int VoiceVolume { get; set; } = 80;
        public bool MuteOnLostFocus { get; set; } = false;

        public void ApplyTo(Form form)
        {
            form.TopMost = false;
            form.WindowState = FormWindowState.Normal;

            if (Mode == WindowMode.Windowed)
            {
                form.FormBorderStyle = FormBorderStyle.FixedSingle;
                form.MaximizeBox = false;
                form.ClientSize = Size.Size;

                var area = Screen.FromControl(form).WorkingArea;
                form.Location = new Point(
                    area.X + (area.Width - form.Width) / 2,
                    area.Y + (area.Height - form.Height) / 2);
            }
            else
            {
                form.FormBorderStyle = FormBorderStyle.None;
                form.Bounds = Screen.FromControl(form).Bounds;
                form.Activate();
            }
        }

        public void ApplyAudio()
        {
            Audio.SetMasterVolume(MasterVolume);
            Audio.SetVolume(AudioBus.Music, MusicVolume);
            Audio.SetVolume(AudioBus.Sfx, SfxVolume);
            Audio.SetVolume(AudioBus.Voice, VoiceVolume);
        }

        public static WindowSettings Load()
        {
            try { return ReadSaved(); }
            catch (ConfigurationErrorsException ex)
            {
                // corrupted user.config: start with defaults instead of not starting at all
                System.Diagnostics.Debug.WriteLine($"Bad settings file: {ex.Message}");
                return new WindowSettings();
            }
        }

        public static WindowSettings ReadSaved()
        {
            var saved = Properties.Settings.Default;
            var result = new WindowSettings();

            if (Enum.TryParse(saved.WindowMode, out WindowMode mode))
                result.Mode = mode;

            var size = new WindowSizeOption(saved.WindowWidth, saved.WindowHeight);
            if (AllSizes.Contains(size)) // ignore stale or invalid saved values
                result.Size = size;

            if (!string.IsNullOrEmpty(saved.Language) && Loc.Available().Contains(saved.Language))
                result.Language = saved.Language;

            result.MasterVolume = Math.Clamp(saved.MasterVolume, 0, 100); // ignore stale or invalid values
            result.MusicVolume = Math.Clamp(saved.MusicVolume, 0, 100);
            result.SfxVolume = Math.Clamp(saved.SfxVolume, 0, 100);
            result.VoiceVolume = Math.Clamp(saved.VoiceVolume, 0, 100);
            result.MuteOnLostFocus = saved.MuteOnLostFocus;

            return result;
        }

        public void Save()
        {
            var saved = Properties.Settings.Default;
            saved.WindowMode = Mode.ToString();
            saved.WindowWidth = Size.Width;
            saved.WindowHeight = Size.Height;
            saved.Language = Language;
            saved.MasterVolume = MasterVolume;
            saved.MusicVolume = MusicVolume;
            saved.SfxVolume = SfxVolume;
            saved.VoiceVolume = VoiceVolume;
            saved.MuteOnLostFocus = MuteOnLostFocus;
            saved.Save(); // writes user.config
        }
    }
}
