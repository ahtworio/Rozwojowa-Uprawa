using Rozwojowa_Uprawa.src.Framework;
using System.Data;


namespace Rozwojowa_Uprawa
{
    public partial class SettingsPanel : NavigablePanel
    {
        private WindowSettings settings = null!;
        private WindowMode selectedMode; // pending choice, not yet applied

        public event EventHandler? ApplyClicked;

        private bool HasPendingChanges() =>
            selectedMode != settings.Mode || (selectedMode == WindowMode.Windowed && comboBox_WindowSizes.SelectedItem is WindowSizeOption size && size != settings.Size);

        public SettingsPanel()
        {
            InitializeComponent();
            radio_WMode_Windowed.Tag = WindowMode.Windowed;
            radio_WMode_Fullscreen.Tag = WindowMode.Fullscreen;
            radio_WMode_Windowed.CheckedChanged += WindowModeRadio_CheckedChanged;
            radio_WMode_Fullscreen.CheckedChanged += WindowModeRadio_CheckedChanged;
            SetGroups(
            new Control[] { panel_WindowModes, comboBox_WindowSizes },  // group 1: Display
            new Control[] { button_Return, button_Apply }         // last group: Apply / Back
            );
            SetGroupEntry(1, () => HasPendingChanges() ? button_Apply : button_Return);
        }

        // Call when the panel opens, so it always shows the current applied settings
        public void LoadFrom(WindowSettings settings, Size monitorArea)
        {
            this.settings = settings;

            var available = WindowSettings.AllSizes
                .Where(s => s.Width <= monitorArea.Width && s.Height <= monitorArea.Height)
                .ToArray();

            comboBox_WindowSizes.DataSource = available;
            comboBox_WindowSizes.SelectedItem = available.Contains(settings.Size) ? settings.Size : available[^1];

            selectedMode = settings.Mode;
            radio_WMode_Windowed.Checked = settings.Mode == WindowMode.Windowed;
            radio_WMode_Fullscreen.Checked = settings.Mode == WindowMode.Fullscreen;
            comboBox_WindowSizes.Enabled = selectedMode == WindowMode.Windowed;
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
            if (comboBox_WindowSizes.SelectedItem is not WindowSizeOption option) return;

            settings.Mode = selectedMode;
            settings.Size = option;
            ApplyClicked?.Invoke(this, EventArgs.Empty); // the form decides what "apply" does
        }

        private void btnClose_Click(object sender, EventArgs e) => RaiseCloseRequested();
    }
}
