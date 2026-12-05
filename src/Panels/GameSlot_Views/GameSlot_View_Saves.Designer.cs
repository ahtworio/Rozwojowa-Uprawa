namespace Rozwojowa_Uprawa.src.Panels
{
    partial class GameSlot_View_Saves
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
            panel_Saves = new TableLayoutPanel();
            label_Slot = new Label();
            button_Overview = new Button();
            panel_Saves.SuspendLayout();
            SuspendLayout();
            // 
            // panel_Saves
            // 
            panel_Saves.ColumnCount = 1;
            panel_Saves.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            panel_Saves.Controls.Add(label_Slot, 0, 0);
            panel_Saves.Controls.Add(button_Overview, 0, 4);
            panel_Saves.Dock = DockStyle.Fill;
            panel_Saves.Location = new Point(0, 0);
            panel_Saves.Name = "panel_Saves";
            panel_Saves.RowCount = 5;
            panel_Saves.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            panel_Saves.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            panel_Saves.RowStyles.Add(new RowStyle(SizeType.Absolute, 73F));
            panel_Saves.RowStyles.Add(new RowStyle(SizeType.Absolute, 252F));
            panel_Saves.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            panel_Saves.Size = new Size(340, 470);
            panel_Saves.TabIndex = 0;
            // 
            // label_Slot
            // 
            label_Slot.AutoSize = true;
            label_Slot.Dock = DockStyle.Bottom;
            label_Slot.Font = new Font("Segoe UI", 11F);
            label_Slot.Location = new Point(3, 11);
            label_Slot.Name = "label_Slot";
            label_Slot.Padding = new Padding(3, 0, 0, 9);
            label_Slot.Size = new Size(334, 29);
            label_Slot.TabIndex = 0;
            label_Slot.Text = "Slot {0} - Saves";
            // 
            // button_Overview
            // 
            button_Overview.Dock = DockStyle.Fill;
            button_Overview.Location = new Point(3, 433);
            button_Overview.Name = "button_Overview";
            button_Overview.Size = new Size(334, 34);
            button_Overview.TabIndex = 1;
            button_Overview.Text = "Overview";
            button_Overview.UseVisualStyleBackColor = true;
            button_Overview.Click += btnOverview_Click;
            // 
            // GameSlot_View_Saves
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel_Saves);
            Name = "GameSlot_View_Saves";
            Size = new Size(340, 470);
            panel_Saves.ResumeLayout(false);
            panel_Saves.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel panel_Saves;
        private Label label_Slot;
        private Button button_Overview;
    }
}
