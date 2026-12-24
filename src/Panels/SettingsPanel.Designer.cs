namespace Rozwojowa_Uprawa.src.Panels
{
    partial class SettingsPanel
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label_WindowMode = new Label();
            groupBox_WindowSettings = new GroupBox();
            panel_WindowModes = new FlowLayoutPanel();
            radio_WMode_Windowed = new RadioButton();
            radio_WMode_Fullscreen = new RadioButton();
            label_WindowSizes = new Label();
            comboBox_WindowSizes = new ComboBox();
            button_Apply = new Button();
            button_Return = new Button();
            label_OptionsTitle = new Label();
            groupBox_LangSettings = new GroupBox();
            comboBox_Language = new ComboBox();
            label_Language = new Label();
            groupBox_AudioSettings = new GroupBox();
            trackBar_VoiceVol = new TrackBar();
            trackBar_SFXVol = new TrackBar();
            trackBar_MusVol = new TrackBar();
            trackBar_MstrVol = new TrackBar();
            checkBox_MOLF = new CheckBox();
            label_MuteOnLostFocus = new Label();
            label_VoiceVolume = new Label();
            label_SfxVolume = new Label();
            label_MusicVolume = new Label();
            label_MasterVolume = new Label();
            panel1 = new Panel();
            panel2 = new Panel();
            panel3 = new Panel();
            groupBox_WindowSettings.SuspendLayout();
            panel_WindowModes.SuspendLayout();
            groupBox_LangSettings.SuspendLayout();
            groupBox_AudioSettings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trackBar_VoiceVol).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trackBar_SFXVol).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trackBar_MusVol).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trackBar_MstrVol).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // label_WindowMode
            // 
            label_WindowMode.AutoSize = true;
            label_WindowMode.Location = new Point(6, 27);
            label_WindowMode.Name = "label_WindowMode";
            label_WindowMode.Size = new Size(85, 15);
            label_WindowMode.TabIndex = 1;
            label_WindowMode.Text = "Window mode";
            // 
            // groupBox_WindowSettings
            // 
            groupBox_WindowSettings.Controls.Add(panel_WindowModes);
            groupBox_WindowSettings.Controls.Add(label_WindowSizes);
            groupBox_WindowSettings.Controls.Add(comboBox_WindowSizes);
            groupBox_WindowSettings.Controls.Add(label_WindowMode);
            groupBox_WindowSettings.Location = new Point(26, 12);
            groupBox_WindowSettings.Name = "groupBox_WindowSettings";
            groupBox_WindowSettings.Size = new Size(294, 91);
            groupBox_WindowSettings.TabIndex = 1;
            groupBox_WindowSettings.TabStop = false;
            groupBox_WindowSettings.Text = "Window";
            // 
            // panel_WindowModes
            // 
            panel_WindowModes.Controls.Add(radio_WMode_Windowed);
            panel_WindowModes.Controls.Add(radio_WMode_Fullscreen);
            panel_WindowModes.FlowDirection = FlowDirection.RightToLeft;
            panel_WindowModes.Location = new Point(118, 19);
            panel_WindowModes.Margin = new Padding(3, 3, 0, 3);
            panel_WindowModes.Name = "panel_WindowModes";
            panel_WindowModes.Size = new Size(170, 31);
            panel_WindowModes.TabIndex = 5;
            panel_WindowModes.WrapContents = false;
            // 
            // radio_WMode_Windowed
            // 
            radio_WMode_Windowed.Appearance = Appearance.Button;
            radio_WMode_Windowed.AutoSize = true;
            radio_WMode_Windowed.Location = new Point(96, 3);
            radio_WMode_Windowed.Margin = new Padding(3, 3, 0, 3);
            radio_WMode_Windowed.Name = "radio_WMode_Windowed";
            radio_WMode_Windowed.Size = new Size(74, 25);
            radio_WMode_Windowed.TabIndex = 2;
            radio_WMode_Windowed.TabStop = true;
            radio_WMode_Windowed.Text = "Windowed";
            radio_WMode_Windowed.UseVisualStyleBackColor = true;
            // 
            // radio_WMode_Fullscreen
            // 
            radio_WMode_Fullscreen.Appearance = Appearance.Button;
            radio_WMode_Fullscreen.AutoSize = true;
            radio_WMode_Fullscreen.Location = new Point(20, 3);
            radio_WMode_Fullscreen.Name = "radio_WMode_Fullscreen";
            radio_WMode_Fullscreen.Size = new Size(70, 25);
            radio_WMode_Fullscreen.TabIndex = 3;
            radio_WMode_Fullscreen.TabStop = true;
            radio_WMode_Fullscreen.Text = "Fullscreen";
            radio_WMode_Fullscreen.UseVisualStyleBackColor = true;
            // 
            // label_WindowSizes
            // 
            label_WindowSizes.AutoSize = true;
            label_WindowSizes.Location = new Point(6, 59);
            label_WindowSizes.Name = "label_WindowSizes";
            label_WindowSizes.Size = new Size(63, 15);
            label_WindowSizes.TabIndex = 4;
            label_WindowSizes.Text = "Resolution";
            // 
            // comboBox_WindowSizes
            // 
            comboBox_WindowSizes.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox_WindowSizes.FormattingEnabled = true;
            comboBox_WindowSizes.Location = new Point(167, 56);
            comboBox_WindowSizes.Name = "comboBox_WindowSizes";
            comboBox_WindowSizes.Size = new Size(121, 23);
            comboBox_WindowSizes.TabIndex = 4;
            // 
            // button_Apply
            // 
            button_Apply.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button_Apply.Location = new Point(188, 7);
            button_Apply.Name = "button_Apply";
            button_Apply.Size = new Size(144, 23);
            button_Apply.TabIndex = 99;
            button_Apply.Text = "Apply";
            button_Apply.UseVisualStyleBackColor = true;
            button_Apply.Click += btnApply_Click;
            // 
            // button_Return
            // 
            button_Return.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            button_Return.Location = new Point(8, 7);
            button_Return.Name = "button_Return";
            button_Return.Size = new Size(144, 23);
            button_Return.TabIndex = 99;
            button_Return.Text = "Return";
            button_Return.UseVisualStyleBackColor = true;
            button_Return.Click += btnClose_Click;
            // 
            // label_OptionsTitle
            // 
            label_OptionsTitle.Anchor = AnchorStyles.Top;
            label_OptionsTitle.AutoSize = true;
            label_OptionsTitle.Location = new Point(144, 0);
            label_OptionsTitle.Name = "label_OptionsTitle";
            label_OptionsTitle.Padding = new Padding(0, 5, 0, 0);
            label_OptionsTitle.Size = new Size(49, 20);
            label_OptionsTitle.TabIndex = 4;
            label_OptionsTitle.Text = "Options";
            // 
            // groupBox_LangSettings
            // 
            groupBox_LangSettings.Controls.Add(comboBox_Language);
            groupBox_LangSettings.Controls.Add(label_Language);
            groupBox_LangSettings.Location = new Point(26, 109);
            groupBox_LangSettings.Name = "groupBox_LangSettings";
            groupBox_LangSettings.Size = new Size(294, 59);
            groupBox_LangSettings.TabIndex = 100;
            groupBox_LangSettings.TabStop = false;
            groupBox_LangSettings.Text = "Language";
            // 
            // comboBox_Language
            // 
            comboBox_Language.FormattingEnabled = true;
            comboBox_Language.Location = new Point(167, 22);
            comboBox_Language.Name = "comboBox_Language";
            comboBox_Language.Size = new Size(121, 23);
            comboBox_Language.TabIndex = 1;
            // 
            // label_Language
            // 
            label_Language.AutoSize = true;
            label_Language.Location = new Point(6, 25);
            label_Language.Name = "label_Language";
            label_Language.Size = new Size(28, 15);
            label_Language.TabIndex = 0;
            label_Language.Text = "Text";
            // 
            // groupBox_AudioSettings
            // 
            groupBox_AudioSettings.Controls.Add(trackBar_VoiceVol);
            groupBox_AudioSettings.Controls.Add(trackBar_SFXVol);
            groupBox_AudioSettings.Controls.Add(trackBar_MusVol);
            groupBox_AudioSettings.Controls.Add(trackBar_MstrVol);
            groupBox_AudioSettings.Controls.Add(checkBox_MOLF);
            groupBox_AudioSettings.Controls.Add(label_MuteOnLostFocus);
            groupBox_AudioSettings.Controls.Add(label_VoiceVolume);
            groupBox_AudioSettings.Controls.Add(label_SfxVolume);
            groupBox_AudioSettings.Controls.Add(label_MusicVolume);
            groupBox_AudioSettings.Controls.Add(label_MasterVolume);
            groupBox_AudioSettings.Location = new Point(26, 174);
            groupBox_AudioSettings.Name = "groupBox_AudioSettings";
            groupBox_AudioSettings.Size = new Size(294, 259);
            groupBox_AudioSettings.TabIndex = 101;
            groupBox_AudioSettings.TabStop = false;
            groupBox_AudioSettings.Text = "Audio";
            // 
            // trackBar_VoiceVol
            // 
            trackBar_VoiceVol.LargeChange = 10;
            trackBar_VoiceVol.Location = new Point(150, 172);
            trackBar_VoiceVol.Maximum = 100;
            trackBar_VoiceVol.Name = "trackBar_VoiceVol";
            trackBar_VoiceVol.Size = new Size(138, 45);
            trackBar_VoiceVol.SmallChange = 5;
            trackBar_VoiceVol.TabIndex = 9;
            trackBar_VoiceVol.TickStyle = TickStyle.None;
            // 
            // trackBar_SFXVol
            // 
            trackBar_SFXVol.LargeChange = 10;
            trackBar_SFXVol.Location = new Point(150, 121);
            trackBar_SFXVol.Maximum = 100;
            trackBar_SFXVol.Name = "trackBar_SFXVol";
            trackBar_SFXVol.Size = new Size(138, 45);
            trackBar_SFXVol.SmallChange = 5;
            trackBar_SFXVol.TabIndex = 8;
            trackBar_SFXVol.TickStyle = TickStyle.None;
            // 
            // trackBar_MusVol
            // 
            trackBar_MusVol.LargeChange = 10;
            trackBar_MusVol.Location = new Point(150, 70);
            trackBar_MusVol.Maximum = 100;
            trackBar_MusVol.Name = "trackBar_MusVol";
            trackBar_MusVol.Size = new Size(138, 45);
            trackBar_MusVol.SmallChange = 5;
            trackBar_MusVol.TabIndex = 7;
            trackBar_MusVol.TickStyle = TickStyle.None;
            // 
            // trackBar_MstrVol
            // 
            trackBar_MstrVol.LargeChange = 10;
            trackBar_MstrVol.Location = new Point(150, 19);
            trackBar_MstrVol.Maximum = 100;
            trackBar_MstrVol.Name = "trackBar_MstrVol";
            trackBar_MstrVol.Size = new Size(138, 45);
            trackBar_MstrVol.SmallChange = 5;
            trackBar_MstrVol.TabIndex = 6;
            trackBar_MstrVol.TickStyle = TickStyle.None;
            // 
            // checkBox_MOLF
            // 
            checkBox_MOLF.Appearance = Appearance.Button;
            checkBox_MOLF.AutoSize = true;
            checkBox_MOLF.Location = new Point(250, 223);
            checkBox_MOLF.Name = "checkBox_MOLF";
            checkBox_MOLF.Size = new Size(38, 25);
            checkBox_MOLF.TabIndex = 5;
            checkBox_MOLF.Text = "OFF";
            checkBox_MOLF.UseVisualStyleBackColor = true;
            checkBox_MOLF.CheckedChanged += checkBox_MOLF_CheckedChanged;
            // 
            // label_MuteOnLostFocus
            // 
            label_MuteOnLostFocus.AutoSize = true;
            label_MuteOnLostFocus.Location = new Point(6, 228);
            label_MuteOnLostFocus.Name = "label_MuteOnLostFocus";
            label_MuteOnLostFocus.Size = new Size(171, 15);
            label_MuteOnLostFocus.TabIndex = 4;
            label_MuteOnLostFocus.Text = "Mute When Window Is Inactive";
            // 
            // label_VoiceVolume
            // 
            label_VoiceVolume.AutoSize = true;
            label_VoiceVolume.Location = new Point(6, 172);
            label_VoiceVolume.Name = "label_VoiceVolume";
            label_VoiceVolume.Size = new Size(78, 15);
            label_VoiceVolume.TabIndex = 3;
            label_VoiceVolume.Text = "Voice Volume";
            // 
            // label_SfxVolume
            // 
            label_SfxVolume.AutoSize = true;
            label_SfxVolume.Location = new Point(6, 121);
            label_SfxVolume.Name = "label_SfxVolume";
            label_SfxVolume.Size = new Size(122, 15);
            label_SfxVolume.TabIndex = 2;
            label_SfxVolume.Text = "Sound Effects Volume";
            // 
            // label_MusicVolume
            // 
            label_MusicVolume.AutoSize = true;
            label_MusicVolume.Location = new Point(6, 70);
            label_MusicVolume.Name = "label_MusicVolume";
            label_MusicVolume.Size = new Size(82, 15);
            label_MusicVolume.TabIndex = 1;
            label_MusicVolume.Text = "Music Volume";
            // 
            // label_MasterVolume
            // 
            label_MasterVolume.AutoSize = true;
            label_MasterVolume.Location = new Point(6, 19);
            label_MasterVolume.Name = "label_MasterVolume";
            label_MasterVolume.Size = new Size(86, 15);
            label_MasterVolume.TabIndex = 0;
            label_MasterVolume.Text = "Master Volume";
            // 
            // panel1
            // 
            panel1.Controls.Add(label_OptionsTitle);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(340, 28);
            panel1.TabIndex = 102;
            // 
            // panel2
            // 
            panel2.Controls.Add(button_Return);
            panel2.Controls.Add(button_Apply);
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(0, 452);
            panel2.Name = "panel2";
            panel2.Size = new Size(340, 38);
            panel2.TabIndex = 103;
            // 
            // panel3
            // 
            panel3.AutoScroll = true;
            panel3.Controls.Add(groupBox_WindowSettings);
            panel3.Controls.Add(groupBox_LangSettings);
            panel3.Controls.Add(groupBox_AudioSettings);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(0, 28);
            panel3.Name = "panel3";
            panel3.Size = new Size(340, 424);
            panel3.TabIndex = 5;
            // 
            // SettingsPanel
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel3);
            Controls.Add(panel1);
            Controls.Add(panel2);
            Name = "SettingsPanel";
            Size = new Size(340, 490);
            groupBox_WindowSettings.ResumeLayout(false);
            groupBox_WindowSettings.PerformLayout();
            panel_WindowModes.ResumeLayout(false);
            panel_WindowModes.PerformLayout();
            groupBox_LangSettings.ResumeLayout(false);
            groupBox_LangSettings.PerformLayout();
            groupBox_AudioSettings.ResumeLayout(false);
            groupBox_AudioSettings.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)trackBar_VoiceVol).EndInit();
            ((System.ComponentModel.ISupportInitialize)trackBar_SFXVol).EndInit();
            ((System.ComponentModel.ISupportInitialize)trackBar_MusVol).EndInit();
            ((System.ComponentModel.ISupportInitialize)trackBar_MstrVol).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label label_WindowMode;
        private GroupBox groupBox_WindowSettings;
        private RadioButton radio_WMode_Windowed;
        private RadioButton radio_WMode_Fullscreen;
        private Label label_WindowSizes;
        private ComboBox comboBox_WindowSizes;
        private Button button_Apply;
        private Button button_Return;
        private Label label_OptionsTitle;
        private GroupBox groupBox_LangSettings;
        private Label label_Language;
        private ComboBox comboBox_Language;
        private GroupBox groupBox_AudioSettings;
        private Label label_VoiceVolume;
        private Label label_SfxVolume;
        private Label label_MusicVolume;
        private Label label_MasterVolume;
        private Label label_MuteOnLostFocus;
        private CheckBox checkBox_MOLF;
        private TrackBar trackBar_MstrVol;
        private TrackBar trackBar_VoiceVol;
        private TrackBar trackBar_SFXVol;
        private TrackBar trackBar_MusVol;
        private Panel panel1;
        private Panel panel3;
        private Panel panel2;
        private FlowLayoutPanel panel_WindowModes;
    }
}
