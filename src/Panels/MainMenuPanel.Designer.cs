namespace Rozwojowa_Uprawa.src.Panels
{
    partial class MainMenuPanel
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
            button_Start = new Button();
            button_Options = new Button();
            button_About = new Button();
            button_Quit = new Button();
            button_Continue = new Button();
            SuspendLayout();
            // 
            // button_Start
            // 
            button_Start.Location = new Point(38, 37);
            button_Start.Name = "button_Start";
            button_Start.Size = new Size(75, 23);
            button_Start.TabIndex = 0;
            button_Start.Text = "Start";
            button_Start.UseVisualStyleBackColor = true;
            button_Start.Click += btnStart_Click;
            // 
            // button_Options
            // 
            button_Options.Location = new Point(38, 66);
            button_Options.Name = "button_Options";
            button_Options.Size = new Size(75, 23);
            button_Options.TabIndex = 1;
            button_Options.Text = "Settings";
            button_Options.UseVisualStyleBackColor = true;
            button_Options.Click += btnOptions_Click;
            // 
            // button_About
            // 
            button_About.Location = new Point(38, 95);
            button_About.Name = "button_About";
            button_About.Size = new Size(75, 23);
            button_About.TabIndex = 2;
            button_About.Text = "About";
            button_About.UseVisualStyleBackColor = true;
            button_About.Click += btnAbout_Click;
            // 
            // button_Quit
            // 
            button_Quit.Location = new Point(38, 124);
            button_Quit.Name = "button_Quit";
            button_Quit.Size = new Size(75, 23);
            button_Quit.TabIndex = 3;
            button_Quit.Text = "Exit Game";
            button_Quit.UseVisualStyleBackColor = true;
            button_Quit.Click += btnQuit_Click;
            // 
            // button_Continue
            // 
            button_Continue.Enabled = false;
            button_Continue.Location = new Point(38, 8);
            button_Continue.Name = "button_Continue";
            button_Continue.Size = new Size(75, 23);
            button_Continue.TabIndex = 4;
            button_Continue.Text = "Continue";
            button_Continue.UseVisualStyleBackColor = true;
            button_Continue.Click += btnContinue_Click;
            // 
            // MainMenuPanel
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Transparent;
            Controls.Add(button_Continue);
            Controls.Add(button_Quit);
            Controls.Add(button_About);
            Controls.Add(button_Options);
            Controls.Add(button_Start);
            Name = "MainMenuPanel";
            ResumeLayout(false);
        }

        #endregion

        private Button button_Start;
        private Button button_Options;
        private Button button_About;
        private Button button_Quit;
        private Button button_Continue;
    }
}
