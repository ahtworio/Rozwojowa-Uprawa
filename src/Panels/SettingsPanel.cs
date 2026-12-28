using Rozwojowa_Uprawa.src.Framework;

namespace Rozwojowa_Uprawa.src.Panels
{
    public partial class SettingsPanel : NavigablePanel
    {
        private const string PreviewSound = "sfx/test.opus";
        private WindowSettings settings = null!;
        private WindowMode selectedMode; // pending choice, not yet applied
        // sliders whose value changed since their last preview blip
        private readonly HashSet<TrackBar> previewPending = new();

        public event EventHandler? ApplyClicked;

        private sealed record LangItem(string Code, string Name)
        {
            public override string ToString() => Name;
        }

        private bool HasPendingChanges() => DisplayChanged() || LanguageChanged() || AudioChanged();

        private bool DisplayChanged() =>
            selectedMode != settings.Mode
            || (selectedMode == WindowMode.Windowed
                && comboBox_WindowSizes.SelectedItem is WindowSizeOption size
                && size != settings.Size);

        private bool LanguageChanged() =>
            comboBox_Language.SelectedItem is LangItem lang && lang.Code != settings.Language;

        private bool AudioChanged() =>
            trackBar_MstrVol.Value != settings.MasterVolume
            || trackBar_MusVol.Value != settings.MusicVolume
            || trackBar_SFXVol.Value != settings.SfxVolume
            || trackBar_VoiceVol.Value != settings.VoiceVolume
            || checkBox_MOLF.Checked != settings.MuteOnLostFocus;

        protected override void ApplyLanguage()
        {
            groupBox_WindowSettings.Text = Loc.Get("settings.display.title");
            label_WindowMode.Text = Loc.Get("settings.display.windowMode.label");
            radio_WMode_Windowed.Text = Loc.Get("settings.display.windowMode.windowed");
            radio_WMode_Fullscreen.Text = Loc.Get("settings.display.windowMode.fullscreen");
            label_WindowSizes.Text = Loc.Get("settings.display.resolution.label");

            groupBox_LangSettings.Text = Loc.Get("settings.language.title");
            label_Language.Text = Loc.Get("settings.language.label");

            groupBox_AudioSettings.Text = Loc.Get("settings.audio.title");
            label_MasterVolume.Text = Loc.Get("settings.audio.volume.master.label");
            label_MusicVolume.Text = Loc.Get("settings.audio.volume.music.label");
            label_SfxVolume.Text = Loc.Get("settings.audio.volume.sfx.label");
            label_VoiceVolume.Text = Loc.Get("settings.audio.volume.voice.label");
            label_MuteOnLostFocus.Text = Loc.Get("settings.audio.MuteOnLostFocus");

            button_Apply.Text = Loc.Get("settings.buttons.apply");
            button_Return.Text = Loc.Get("settings.buttons.return");
        }

        public SettingsPanel()
        {
            InitializeComponent();
            //signals for audio live preview
            trackBar_MstrVol.ValueChanged += (s, e) => Audio.SetMasterVolume(trackBar_MstrVol.Value);
            trackBar_MusVol.ValueChanged += (s, e) => Audio.SetVolume(AudioBus.Music, trackBar_MusVol.Value);
            trackBar_SFXVol.ValueChanged += (s, e) => Audio.SetVolume(AudioBus.Sfx, trackBar_SFXVol.Value);
            trackBar_VoiceVol.ValueChanged += (s, e) => Audio.SetVolume(AudioBus.Voice, trackBar_VoiceVol.Value);
            HookPreview(trackBar_MstrVol, AudioBus.Sfx);   // master has no sound of its own, so use SFX
            HookPreview(trackBar_SFXVol, AudioBus.Sfx);
            HookPreview(trackBar_VoiceVol, AudioBus.Voice); // same file for now, so the Voice slider is audible
            label_VoiceVolume.Visible = trackBar_VoiceVol.Visible = false; // nobody talks in the game yet; delete this line when somebody does
            //
            radio_WMode_Windowed.Tag = WindowMode.Windowed;
            radio_WMode_Fullscreen.Tag = WindowMode.Fullscreen;
            radio_WMode_Windowed.CheckedChanged += WindowModeRadio_CheckedChanged;
            radio_WMode_Fullscreen.CheckedChanged += WindowModeRadio_CheckedChanged;
            SetGroups(
                [ panel_WindowModes, comboBox_WindowSizes ],  // group 0: Display
                [ comboBox_Language ], //group 1: Language 
                [ trackBar_MstrVol, trackBar_MusVol, trackBar_SFXVol, trackBar_VoiceVol, checkBox_MOLF ], //Group 2: Audio
                [ button_Return, button_Apply ]         // last group: Back / Apply
            );
            SetGroupEntry(3, () => HasPendingChanges() ? button_Apply : button_Return);
            ApplyLanguage();
        }

        // Call when the panel opens, so it always shows the current applied settings
        public void LoadFrom(WindowSettings settings, Size monitorArea)
        {
            this.settings = settings;

            var available = WindowSettings.AllSizes
                .Where(s => s.Width <= monitorArea.Width && s.Height <= monitorArea.Height)
                .ToArray();

            comboBox_WindowSizes.DataSource = available;
            comboBox_WindowSizes.SelectedItem = available.Contains(settings.Size) ? settings.Size : available.LastOrDefault(); // null on a screen too small for any size

            selectedMode = settings.Mode;
            radio_WMode_Windowed.Checked = settings.Mode == WindowMode.Windowed;
            radio_WMode_Fullscreen.Checked = settings.Mode == WindowMode.Fullscreen;
            comboBox_WindowSizes.Enabled = selectedMode == WindowMode.Windowed;
            var langs = Loc.Available().Select(c => new LangItem(c, Loc.NameOf(c))).ToList();
            comboBox_Language.DataSource = langs;
            comboBox_Language.SelectedItem = langs.FirstOrDefault(l => l.Code == settings.Language) ?? langs[0];
            trackBar_MstrVol.Value = settings.MasterVolume;
            trackBar_MusVol.Value = settings.MusicVolume;
            trackBar_SFXVol.Value = settings.SfxVolume;
            trackBar_VoiceVol.Value = settings.VoiceVolume;
            checkBox_MOLF.Checked = settings.MuteOnLostFocus;
            previewPending.Clear();
        }

        private void WindowModeRadio_CheckedChanged(object? sender, EventArgs e)
        {
            if (sender is RadioButton { Checked: true, Tag: WindowMode m })
            {
                selectedMode = m;
                comboBox_WindowSizes.Enabled = m == WindowMode.Windowed;
            }
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            settings.Mode = selectedMode;
            if (comboBox_WindowSizes.SelectedItem is WindowSizeOption size) settings.Size = size;
            if (comboBox_Language.SelectedItem is LangItem language)
            {
                settings.Language = language.Code;
            }
            settings.MasterVolume = trackBar_MstrVol.Value;
            settings.MusicVolume = trackBar_MusVol.Value;
            settings.SfxVolume = trackBar_SFXVol.Value;
            settings.VoiceVolume = trackBar_VoiceVol.Value;
            settings.MuteOnLostFocus = checkBox_MOLF.Checked;
            ApplyClicked?.Invoke(this, EventArgs.Empty); // the form decides what "apply" does
        }

        private void btnClose_Click(object sender, EventArgs e) => RaiseCloseRequested();

        private void checkBox_MOLF_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox_MOLF.Checked)
            {
                checkBox_MOLF.Text = "ON";
            }
            else { checkBox_MOLF.Text = "OFF"; }
        }

        // plays a sound when the user finishes adjusting a slider, so they can judge the level
        private void HookPreview(TrackBar bar, AudioBus bus)
        {
            void Preview()
            {
                if (!previewPending.Remove(bar)) return; // nothing changed, stay silent
                Audio.Play(bus, PreviewSound);
            }

            bar.ValueChanged += (s, e) => previewPending.Add(bar);
            bar.MouseUp += (s, e) => Preview();
            bar.KeyUp += (s, e) => Preview(); // no key filter needed now, a changed value is the only trigger
        }
    }
}