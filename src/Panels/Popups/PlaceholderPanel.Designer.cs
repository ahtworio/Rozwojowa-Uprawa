namespace Rozwojowa_Uprawa.src.Panels
{
    partial class PlaceholderPanel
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
            panel_Box = new Panel();
            label_PlaceholderWarning = new Label();
            button_Return = new Button();
            panel_Box.SuspendLayout();
            SuspendLayout();
            // 
            // panel_Box
            // 
            panel_Box.Anchor = AnchorStyles.None;
            panel_Box.Controls.Add(label_PlaceholderWarning);
            panel_Box.Controls.Add(button_Return);
            panel_Box.Location = new Point(3, 3);
            panel_Box.Name = "panel_Box";
            panel_Box.Size = new Size(320, 160);
            panel_Box.TabIndex = 0;
            // 
            // label_PlaceholderWarning
            // 
            label_PlaceholderWarning.Dock = DockStyle.Fill;
            label_PlaceholderWarning.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label_PlaceholderWarning.Location = new Point(0, 0);
            label_PlaceholderWarning.Name = "label_PlaceholderWarning";
            label_PlaceholderWarning.Size = new Size(320, 137);
            label_PlaceholderWarning.TabIndex = 1;
            label_PlaceholderWarning.Text = "label1";
            label_PlaceholderWarning.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // button_Return
            // 
            button_Return.Dock = DockStyle.Bottom;
            button_Return.Location = new Point(0, 137);
            button_Return.Name = "button_Return";
            button_Return.Size = new Size(320, 23);
            button_Return.TabIndex = 0;
            button_Return.Text = "return";
            button_Return.UseVisualStyleBackColor = true;
            button_Return.Click += btnReturn_Click;
            // 
            // PlaceholderPanel
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel_Box);
            Name = "PlaceholderPanel";
            Size = new Size(326, 166);
            UseBackdrop = true;
            panel_Box.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel_Box;
        private Label label_PlaceholderWarning;
        private Button button_Return;
    }
}
