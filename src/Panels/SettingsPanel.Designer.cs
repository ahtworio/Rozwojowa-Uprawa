namespace Rozwojowa_Uprawa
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
            panel_WindowModes = new Panel();
            radio_WMode_Fullscreen = new RadioButton();
            radio_WMode_Windowed = new RadioButton();
            label_WindowSizes = new Label();
            comboBox_WindowSizes = new ComboBox();
            button_Apply = new Button();
            button_Return = new Button();
            label_OptionsTitle = new Label();
            groupBox_WindowSettings.SuspendLayout();
            panel_WindowModes.SuspendLayout();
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
            groupBox_WindowSettings.Location = new Point(3, 23);
            groupBox_WindowSettings.Name = "groupBox_WindowSettings";
            groupBox_WindowSettings.Size = new Size(294, 103);
            groupBox_WindowSettings.TabIndex = 1;
            groupBox_WindowSettings.TabStop = false;
            groupBox_WindowSettings.Text = "Window";
            // 
            // panel_WindowModes
            // 
            panel_WindowModes.Controls.Add(radio_WMode_Fullscreen);
            panel_WindowModes.Controls.Add(radio_WMode_Windowed);
            panel_WindowModes.Location = new Point(97, 19);
            panel_WindowModes.Name = "panel_WindowModes";
            panel_WindowModes.Size = new Size(156, 31);
            panel_WindowModes.TabIndex = 1;
            // 
            // radio_WMode_Fullscreen
            // 
            radio_WMode_Fullscreen.Appearance = Appearance.Button;
            radio_WMode_Fullscreen.AutoSize = true;
            radio_WMode_Fullscreen.Location = new Point(3, 3);
            radio_WMode_Fullscreen.Name = "radio_WMode_Fullscreen";
            radio_WMode_Fullscreen.Size = new Size(70, 25);
            radio_WMode_Fullscreen.TabIndex = 3;
            radio_WMode_Fullscreen.TabStop = true;
            radio_WMode_Fullscreen.Text = "Fullscreen";
            radio_WMode_Fullscreen.UseVisualStyleBackColor = true;
            // 
            // radio_WMode_Windowed
            // 
            radio_WMode_Windowed.Appearance = Appearance.Button;
            radio_WMode_Windowed.AutoSize = true;
            radio_WMode_Windowed.Location = new Point(79, 3);
            radio_WMode_Windowed.Name = "radio_WMode_Windowed";
            radio_WMode_Windowed.Size = new Size(74, 25);
            radio_WMode_Windowed.TabIndex = 2;
            radio_WMode_Windowed.TabStop = true;
            radio_WMode_Windowed.Text = "Windowed";
            radio_WMode_Windowed.UseVisualStyleBackColor = true;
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
            comboBox_WindowSizes.Location = new Point(100, 56);
            comboBox_WindowSizes.Name = "comboBox_WindowSizes";
            comboBox_WindowSizes.Size = new Size(121, 23);
            comboBox_WindowSizes.TabIndex = 4;
            // 
            // button_Apply
            // 
            button_Apply.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button_Apply.Location = new Point(153, 341);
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
            button_Return.Location = new Point(3, 341);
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
            label_OptionsTitle.Location = new Point(121, 0);
            label_OptionsTitle.Name = "label_OptionsTitle";
            label_OptionsTitle.Padding = new Padding(0, 5, 0, 0);
            label_OptionsTitle.Size = new Size(49, 20);
            label_OptionsTitle.TabIndex = 4;
            label_OptionsTitle.Text = "Options";
            // 
            // SettingsPanel
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(label_OptionsTitle);
            Controls.Add(button_Return);
            Controls.Add(button_Apply);
            Controls.Add(groupBox_WindowSettings);
            Name = "SettingsPanel";
            Size = new Size(300, 367);
            groupBox_WindowSettings.ResumeLayout(false);
            groupBox_WindowSettings.PerformLayout();
            panel_WindowModes.ResumeLayout(false);
            panel_WindowModes.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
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
        private Panel panel_WindowModes;
    }
}
