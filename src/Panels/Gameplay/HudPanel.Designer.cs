namespace Rozwojowa_Uprawa.src.Panels.Gameplay
{
    partial class HudPanel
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
            tableLayoutPanel1 = new TableLayoutPanel();
            button_Pause = new Button();
            button_Notepad = new Button();
            label_Week = new Label();
            label_WeekLeftTitle = new Label();
            label_Hour = new Label();
            label_WeeksLeft = new Label();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(button_Pause, 0, 0);
            tableLayoutPanel1.Controls.Add(button_Notepad, 0, 1);
            tableLayoutPanel1.Controls.Add(label_Week, 0, 2);
            tableLayoutPanel1.Controls.Add(label_WeekLeftTitle, 0, 3);
            tableLayoutPanel1.Controls.Add(label_Hour, 0, 5);
            tableLayoutPanel1.Controls.Add(label_WeeksLeft, 0, 4);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 6;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 55F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 55F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 27F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 27F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 77F));
            tableLayoutPanel1.Size = new Size(210, 268);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // button_Pause
            // 
            button_Pause.Dock = DockStyle.Fill;
            button_Pause.Font = new Font("Segoe UI", 14F);
            button_Pause.Location = new Point(9, 9);
            button_Pause.Margin = new Padding(9);
            button_Pause.Name = "button_Pause";
            button_Pause.Size = new Size(192, 37);
            button_Pause.TabIndex = 0;
            button_Pause.Text = "Pause";
            button_Pause.UseVisualStyleBackColor = true;
            button_Pause.Click += btnPause_Click;
            // 
            // button_Notepad
            // 
            button_Notepad.Dock = DockStyle.Fill;
            button_Notepad.Font = new Font("Segoe UI", 14F);
            button_Notepad.Location = new Point(9, 64);
            button_Notepad.Margin = new Padding(9);
            button_Notepad.Name = "button_Notepad";
            button_Notepad.Size = new Size(192, 37);
            button_Notepad.TabIndex = 1;
            button_Notepad.Text = "Notepad";
            button_Notepad.UseVisualStyleBackColor = true;
            button_Notepad.Click += btnNotepad_Click;
            // 
            // label_Week
            // 
            label_Week.AutoSize = true;
            label_Week.Dock = DockStyle.Fill;
            label_Week.Font = new Font("Segoe UI", 14F);
            label_Week.Location = new Point(3, 110);
            label_Week.Name = "label_Week";
            label_Week.Size = new Size(204, 27);
            label_Week.TabIndex = 2;
            label_Week.Text = "Week: {0}";
            label_Week.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label_WeekLeftTitle
            // 
            label_WeekLeftTitle.AutoSize = true;
            label_WeekLeftTitle.Dock = DockStyle.Fill;
            label_WeekLeftTitle.Font = new Font("Segoe UI", 14F);
            label_WeekLeftTitle.Location = new Point(3, 137);
            label_WeekLeftTitle.Name = "label_WeekLeftTitle";
            label_WeekLeftTitle.Size = new Size(204, 26);
            label_WeekLeftTitle.TabIndex = 3;
            label_WeekLeftTitle.Text = "Do Zbiorów Pozostało:";
            label_WeekLeftTitle.TextAlign = ContentAlignment.BottomLeft;
            // 
            // label_Hour
            // 
            label_Hour.AutoSize = true;
            label_Hour.Dock = DockStyle.Fill;
            label_Hour.Font = new Font("Segoe UI", 14F);
            label_Hour.Location = new Point(3, 190);
            label_Hour.Name = "label_Hour";
            label_Hour.Size = new Size(204, 78);
            label_Hour.TabIndex = 4;
            label_Hour.Text = "Time: {0}";
            label_Hour.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label_WeeksLeft
            // 
            label_WeeksLeft.AutoSize = true;
            label_WeeksLeft.Dock = DockStyle.Fill;
            label_WeeksLeft.Font = new Font("Segoe UI", 14F);
            label_WeeksLeft.Location = new Point(3, 163);
            label_WeeksLeft.Name = "label_WeeksLeft";
            label_WeeksLeft.Size = new Size(204, 27);
            label_WeeksLeft.TabIndex = 5;
            label_WeeksLeft.Text = "{0} Weeks";
            // 
            // HudPanel
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(tableLayoutPanel1);
            Name = "HudPanel";
            Size = new Size(210, 268);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private Button button_Pause;
        private Button button_Notepad;
        private Label label_Week;
        private Label label_WeekLeftTitle;
        private Label label_Hour;
        private Label label_WeeksLeft;
    }
}
