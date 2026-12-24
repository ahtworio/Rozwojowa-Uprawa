namespace Rozwojowa_Uprawa.src.Panels.GameSlot.Views
{
    partial class GameSlot_View_Empty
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
            panel_Empty = new TableLayoutPanel();
            button_StartGame = new Button();
            label_Slot = new Label();
            panel_Empty.SuspendLayout();
            SuspendLayout();
            // 
            // panel_Empty
            // 
            panel_Empty.ColumnCount = 1;
            panel_Empty.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            panel_Empty.Controls.Add(button_StartGame, 0, 2);
            panel_Empty.Controls.Add(label_Slot, 0, 0);
            panel_Empty.Dock = DockStyle.Fill;
            panel_Empty.Location = new Point(0, 0);
            panel_Empty.Name = "panel_Empty";
            panel_Empty.RowCount = 3;
            panel_Empty.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            panel_Empty.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            panel_Empty.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            panel_Empty.Size = new Size(340, 470);
            panel_Empty.TabIndex = 0;
            // 
            // button_StartGame
            // 
            button_StartGame.Dock = DockStyle.Fill;
            button_StartGame.Location = new Point(3, 433);
            button_StartGame.Name = "button_StartGame";
            button_StartGame.Size = new Size(334, 34);
            button_StartGame.TabIndex = 0;
            button_StartGame.Text = "Start New Game";
            button_StartGame.UseVisualStyleBackColor = true;
            button_StartGame.Click += btnStartNewGame_Click;
            // 
            // label_Slot
            // 
            label_Slot.AutoSize = true;
            label_Slot.Dock = DockStyle.Fill;
            label_Slot.Font = new Font("Segoe UI", 11F);
            label_Slot.Location = new Point(3, 0);
            label_Slot.Name = "label_Slot";
            label_Slot.Padding = new Padding(3, 0, 0, 0);
            label_Slot.Size = new Size(334, 40);
            label_Slot.TabIndex = 1;
            label_Slot.Text = "Slot {0} - Free";
            label_Slot.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // GameSlot_View_Empty
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel_Empty);
            Name = "GameSlot_View_Empty";
            Size = new Size(340, 470);
            panel_Empty.ResumeLayout(false);
            panel_Empty.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel panel_Empty;
        private Button button_StartGame;
        private Label label_Slot;
    }
}
