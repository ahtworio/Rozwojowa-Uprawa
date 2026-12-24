namespace Rozwojowa_Uprawa.src.Panels.Gameplay
{
    partial class YardPanel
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
            button_ToField = new Button();
            button_ToBed = new Button();
            button_ToMarket = new Button();
            button_ToHome = new Button();
            button_Chest = new Button();
            SuspendLayout();
            // 
            // button_ToField
            // 
            button_ToField.AutoSize = true;
            button_ToField.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            button_ToField.Location = new Point(45, 44);
            button_ToField.Name = "button_ToField";
            button_ToField.Size = new Size(55, 25);
            button_ToField.TabIndex = 0;
            button_ToField.Text = "ToField";
            button_ToField.UseVisualStyleBackColor = true;
            // 
            // button_ToBed
            // 
            button_ToBed.AutoSize = true;
            button_ToBed.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            button_ToBed.Location = new Point(187, 44);
            button_ToBed.Name = "button_ToBed";
            button_ToBed.Size = new Size(50, 25);
            button_ToBed.TabIndex = 1;
            button_ToBed.Text = "ToBed";
            button_ToBed.UseVisualStyleBackColor = true;
            // 
            // button_ToMarket
            // 
            button_ToMarket.AutoSize = true;
            button_ToMarket.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            button_ToMarket.Location = new Point(45, 90);
            button_ToMarket.Name = "button_ToMarket";
            button_ToMarket.Size = new Size(67, 25);
            button_ToMarket.TabIndex = 2;
            button_ToMarket.Text = "ToMarket";
            button_ToMarket.UseVisualStyleBackColor = true;
            // 
            // button_ToHome
            // 
            button_ToHome.AutoSize = true;
            button_ToHome.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            button_ToHome.Location = new Point(187, 101);
            button_ToHome.Name = "button_ToHome";
            button_ToHome.Size = new Size(63, 25);
            button_ToHome.TabIndex = 3;
            button_ToHome.Text = "ToHome";
            button_ToHome.UseVisualStyleBackColor = true;
            // 
            // button_Chest
            // 
            button_Chest.AutoSize = true;
            button_Chest.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            button_Chest.Location = new Point(108, 159);
            button_Chest.Name = "button_Chest";
            button_Chest.Size = new Size(47, 25);
            button_Chest.TabIndex = 4;
            button_Chest.Text = "Chest";
            button_Chest.UseVisualStyleBackColor = true;
            button_Chest.Click += btnChest_Click;
            // 
            // YardPanel
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(button_Chest);
            Controls.Add(button_ToHome);
            Controls.Add(button_ToMarket);
            Controls.Add(button_ToBed);
            Controls.Add(button_ToField);
            Name = "YardPanel";
            Size = new Size(358, 247);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button_ToField;
        private Button button_ToBed;
        private Button button_ToMarket;
        private Button button_ToHome;
        private Button button_Chest;
    }
}
