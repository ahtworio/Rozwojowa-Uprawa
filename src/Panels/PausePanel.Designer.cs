namespace Rozwojowa_Uprawa.src.Panels.Popups
{
    partial class PausePanel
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
            table_Box = new TableLayoutPanel();
            button_Resume = new Button();
            button_Save = new Button();
            button_Options = new Button();
            button_MainMenu = new Button();
            label_Title = new Label();
            table_Box.SuspendLayout();
            SuspendLayout();
            // 
            // table_Box
            // 
            table_Box.Anchor = AnchorStyles.Left;
            table_Box.BackColor = Color.Transparent;
            table_Box.ColumnCount = 1;
            table_Box.ColumnStyles.Add(new ColumnStyle());
            table_Box.Controls.Add(button_Resume, 0, 1);
            table_Box.Controls.Add(button_Save, 0, 2);
            table_Box.Controls.Add(button_Options, 0, 3);
            table_Box.Controls.Add(button_MainMenu, 0, 4);
            table_Box.Controls.Add(label_Title, 0, 0);
            table_Box.Location = new Point(3, 65);
            table_Box.Name = "table_Box";
            table_Box.RowCount = 5;
            table_Box.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            table_Box.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            table_Box.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            table_Box.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            table_Box.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            table_Box.Size = new Size(215, 225);
            table_Box.TabIndex = 0;
            // 
            // button_Resume
            // 
            button_Resume.AutoSize = true;
            button_Resume.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            button_Resume.Dock = DockStyle.Fill;
            button_Resume.Location = new Point(3, 68);
            button_Resume.Name = "button_Resume";
            button_Resume.Size = new Size(209, 34);
            button_Resume.TabIndex = 0;
            button_Resume.Text = "Resume";
            button_Resume.TextAlign = ContentAlignment.MiddleLeft;
            button_Resume.UseVisualStyleBackColor = true;
            button_Resume.Click += btnResume_Click;
            // 
            // button_Save
            // 
            button_Save.AutoSize = true;
            button_Save.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            button_Save.Dock = DockStyle.Fill;
            button_Save.Location = new Point(3, 108);
            button_Save.Name = "button_Save";
            button_Save.Size = new Size(209, 34);
            button_Save.TabIndex = 1;
            button_Save.Text = "Save";
            button_Save.TextAlign = ContentAlignment.MiddleLeft;
            button_Save.UseVisualStyleBackColor = true;
            button_Save.Click += btnSave_Click;
            // 
            // button_Options
            // 
            button_Options.AutoSize = true;
            button_Options.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            button_Options.Dock = DockStyle.Fill;
            button_Options.Location = new Point(3, 148);
            button_Options.Name = "button_Options";
            button_Options.Size = new Size(209, 34);
            button_Options.TabIndex = 2;
            button_Options.Text = "Options";
            button_Options.TextAlign = ContentAlignment.MiddleLeft;
            button_Options.UseVisualStyleBackColor = true;
            button_Options.Click += btnOptions_Click;
            // 
            // button_MainMenu
            // 
            button_MainMenu.AutoSize = true;
            button_MainMenu.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            button_MainMenu.Dock = DockStyle.Fill;
            button_MainMenu.Location = new Point(3, 188);
            button_MainMenu.Name = "button_MainMenu";
            button_MainMenu.Size = new Size(209, 34);
            button_MainMenu.TabIndex = 3;
            button_MainMenu.Text = "Main Menu";
            button_MainMenu.TextAlign = ContentAlignment.MiddleLeft;
            button_MainMenu.UseVisualStyleBackColor = true;
            button_MainMenu.Click += btnMainMenu_Click;
            // 
            // label_Title
            // 
            label_Title.AutoSize = true;
            label_Title.BackColor = Color.Transparent;
            label_Title.Dock = DockStyle.Fill;
            label_Title.Font = new Font("Segoe UI", 20F);
            label_Title.ForeColor = SystemColors.ControlLightLight;
            label_Title.Location = new Point(3, 0);
            label_Title.Name = "label_Title";
            label_Title.Size = new Size(209, 65);
            label_Title.TabIndex = 4;
            label_Title.Text = "Game Paused";
            label_Title.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // PausePanel
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(table_Box);
            Name = "PausePanel";
            Size = new Size(425, 377);
            table_Box.ResumeLayout(false);
            table_Box.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel table_Box;
        private Button button_Resume;
        private Button button_Save;
        private Button button_Options;
        private Button button_MainMenu;
        private Label label_Title;
    }
}
