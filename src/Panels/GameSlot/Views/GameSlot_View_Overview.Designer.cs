namespace Rozwojowa_Uprawa.src.Panels.GameSlot.Views
{
    partial class GameSlot_View_Overview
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
            label_Slot = new Label();
            button_Continue = new Button();
            button_Saves = new Button();
            panel_Overview = new TableLayoutPanel();
            tableLayoutPanel2 = new TableLayoutPanel();
            button_DeleteSlot = new Button();
            pictureBox_Thumbnail = new PictureBox();
            label_SaveData = new Label();
            panel_Overview.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox_Thumbnail).BeginInit();
            SuspendLayout();
            // 
            // label_Slot
            // 
            label_Slot.AutoSize = true;
            label_Slot.Dock = DockStyle.Fill;
            label_Slot.Font = new Font("Segoe UI", 11F);
            label_Slot.Location = new Point(3, 0);
            label_Slot.Name = "label_Slot";
            label_Slot.Size = new Size(247, 34);
            label_Slot.TabIndex = 0;
            label_Slot.Text = "Slot {0} - Overview";
            label_Slot.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // button_Continue
            // 
            button_Continue.Dock = DockStyle.Fill;
            button_Continue.Location = new Point(3, 433);
            button_Continue.Name = "button_Continue";
            button_Continue.Size = new Size(334, 34);
            button_Continue.TabIndex = 1;
            button_Continue.Text = "Continue";
            button_Continue.UseVisualStyleBackColor = true;
            button_Continue.Click += btnContinue_Click;
            // 
            // button_Saves
            // 
            button_Saves.Dock = DockStyle.Fill;
            button_Saves.Location = new Point(3, 393);
            button_Saves.Name = "button_Saves";
            button_Saves.Size = new Size(334, 34);
            button_Saves.TabIndex = 2;
            button_Saves.Text = "Saves";
            button_Saves.UseVisualStyleBackColor = true;
            button_Saves.Click += btnSaves_Click;
            // 
            // panel_Overview
            // 
            panel_Overview.ColumnCount = 1;
            panel_Overview.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            panel_Overview.Controls.Add(button_Continue, 0, 4);
            panel_Overview.Controls.Add(button_Saves, 0, 3);
            panel_Overview.Controls.Add(tableLayoutPanel2, 0, 0);
            panel_Overview.Controls.Add(pictureBox_Thumbnail, 0, 1);
            panel_Overview.Controls.Add(label_SaveData, 0, 2);
            panel_Overview.Dock = DockStyle.Fill;
            panel_Overview.Location = new Point(0, 0);
            panel_Overview.Name = "panel_Overview";
            panel_Overview.RowCount = 5;
            panel_Overview.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            panel_Overview.RowStyles.Add(new RowStyle());
            panel_Overview.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            panel_Overview.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            panel_Overview.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            panel_Overview.Size = new Size(340, 470);
            panel_Overview.TabIndex = 3;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 2;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel2.Controls.Add(label_Slot, 0, 0);
            tableLayoutPanel2.Controls.Add(button_DeleteSlot, 1, 0);
            tableLayoutPanel2.Dock = DockStyle.Top;
            tableLayoutPanel2.Location = new Point(3, 3);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 1;
            tableLayoutPanel2.RowStyles.Add(new RowStyle());
            tableLayoutPanel2.Size = new Size(334, 34);
            tableLayoutPanel2.TabIndex = 3;
            // 
            // button_DeleteSlot
            // 
            button_DeleteSlot.BackColor = Color.Red;
            button_DeleteSlot.Dock = DockStyle.Bottom;
            button_DeleteSlot.FlatStyle = FlatStyle.Flat;
            button_DeleteSlot.Location = new Point(256, 8);
            button_DeleteSlot.Name = "button_DeleteSlot";
            button_DeleteSlot.Size = new Size(75, 23);
            button_DeleteSlot.TabIndex = 4;
            button_DeleteSlot.Text = "Delete";
            button_DeleteSlot.UseVisualStyleBackColor = false;
            button_DeleteSlot.Click += btnDelete_Click;
            // 
            // pictureBox_Thumbnail
            // 
            pictureBox_Thumbnail.Dock = DockStyle.Fill;
            pictureBox_Thumbnail.Location = new Point(3, 43);
            pictureBox_Thumbnail.MaximumSize = new Size(334, 247);
            pictureBox_Thumbnail.Name = "pictureBox_Thumbnail";
            pictureBox_Thumbnail.Size = new Size(334, 152);
            pictureBox_Thumbnail.TabIndex = 4;
            pictureBox_Thumbnail.TabStop = false;
            // 
            // label_SaveData
            // 
            label_SaveData.AutoSize = true;
            label_SaveData.Location = new Point(3, 198);
            label_SaveData.Name = "label_SaveData";
            label_SaveData.Size = new Size(94, 15);
            label_SaveData.TabIndex = 5;
            label_SaveData.Text = "Recent Save Info";
            // 
            // GameSlot_View_Overview
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel_Overview);
            Name = "GameSlot_View_Overview";
            Size = new Size(340, 470);
            panel_Overview.ResumeLayout(false);
            panel_Overview.PerformLayout();
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox_Thumbnail).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label label_Slot;
        private Button button_Continue;
        private Button button_Saves;
        private TableLayoutPanel panel_Overview;
        private TableLayoutPanel tableLayoutPanel2;
        private Button button_DeleteSlot;
        private PictureBox pictureBox_Thumbnail;
        private Label label_SaveData;
    }
}
