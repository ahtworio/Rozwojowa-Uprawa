namespace Rozwojowa_Uprawa.src.Panels.SaveList
{
    partial class SaveEntryRow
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
            label_Name = new Label();
            label_Date = new Label();
            button_Play = new Button();
            button_Delete = new Button();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 32F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 32F));
            tableLayoutPanel1.Controls.Add(label_Name, 0, 0);
            tableLayoutPanel1.Controls.Add(label_Date, 0, 1);
            tableLayoutPanel1.Controls.Add(button_Play, 1, 0);
            tableLayoutPanel1.Controls.Add(button_Delete, 2, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(320, 40);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // label_Name
            // 
            label_Name.AutoSize = true;
            label_Name.Dock = DockStyle.Fill;
            label_Name.Font = new Font("Segoe UI", 11F);
            label_Name.Location = new Point(3, 0);
            label_Name.Name = "label_Name";
            label_Name.Size = new Size(250, 20);
            label_Name.TabIndex = 0;
            label_Name.Text = "Save Name";
            // 
            // label_Date
            // 
            label_Date.Dock = DockStyle.Fill;
            label_Date.ForeColor = SystemColors.GrayText;
            label_Date.Location = new Point(3, 20);
            label_Date.Name = "label_Date";
            label_Date.Size = new Size(250, 20);
            label_Date.TabIndex = 1;
            label_Date.Text = "Date";
            label_Date.TextAlign = ContentAlignment.BottomLeft;
            // 
            // button_Play
            // 
            button_Play.Dock = DockStyle.Fill;
            button_Play.Location = new Point(259, 3);
            button_Play.Name = "button_Play";
            tableLayoutPanel1.SetRowSpan(button_Play, 2);
            button_Play.Size = new Size(26, 34);
            button_Play.TabIndex = 2;
            button_Play.Text = "P";
            button_Play.UseVisualStyleBackColor = true;
            button_Play.Click += btnPlay_Click;
            // 
            // button_Delete
            // 
            button_Delete.Dock = DockStyle.Fill;
            button_Delete.Location = new Point(291, 3);
            button_Delete.Name = "button_Delete";
            tableLayoutPanel1.SetRowSpan(button_Delete, 2);
            button_Delete.Size = new Size(26, 34);
            button_Delete.TabIndex = 3;
            button_Delete.Text = "D";
            button_Delete.UseVisualStyleBackColor = true;
            button_Delete.Click += btnDelete_Click;
            // 
            // SaveEntryRow
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tableLayoutPanel1);
            Name = "SaveEntryRow";
            Size = new Size(320, 40);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private Label label_Name;
        private Label label_Date;
        private Button button_Play;
        private Button button_Delete;
    }
}
