namespace Rozwojowa_Uprawa.src.Panels.Gameplay
{
    partial class LocationPanel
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
            label_Name = new Label();
            button_Back = new Button();
            SuspendLayout();
            // 
            // label_Name
            // 
            label_Name.AutoSize = true;
            label_Name.Font = new Font("Segoe UI", 15F);
            label_Name.Location = new Point(3, 64);
            label_Name.Name = "label_Name";
            label_Name.Size = new Size(65, 28);
            label_Name.TabIndex = 0;
            label_Name.Text = "label1";
            // 
            // button_Back
            // 
            button_Back.AutoSize = true;
            button_Back.Location = new Point(3, 141);
            button_Back.Name = "button_Back";
            button_Back.Size = new Size(75, 25);
            button_Back.TabIndex = 1;
            button_Back.Text = "button1";
            button_Back.UseVisualStyleBackColor = true;
            button_Back.Click += btnBack_Click;
            // 
            // LocationPanel
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(button_Back);
            Controls.Add(label_Name);
            Name = "LocationPanel";
            Size = new Size(295, 167);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label_Name;
        private Button button_Back;
    }
}
