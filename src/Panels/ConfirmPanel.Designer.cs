namespace Rozwojowa_Uprawa
{
    partial class ConfirmPanel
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
            panelBox = new Panel();
            button_Yes = new Button();
            button_No = new Button();
            label_Message = new Label();
            label_Title = new Label();
            panelBox.SuspendLayout();
            SuspendLayout();
            // 
            // panelBox
            // 
            panelBox.Anchor = AnchorStyles.None;
            panelBox.Controls.Add(button_Yes);
            panelBox.Controls.Add(button_No);
            panelBox.Controls.Add(label_Message);
            panelBox.Controls.Add(label_Title);
            panelBox.Location = new Point(3, 47);
            panelBox.Name = "panelBox";
            panelBox.Size = new Size(200, 100);
            panelBox.TabIndex = 0;
            // 
            // button_Yes
            // 
            button_Yes.Location = new Point(122, 74);
            button_Yes.Name = "button_Yes";
            button_Yes.Size = new Size(75, 23);
            button_Yes.TabIndex = 3;
            button_Yes.Text = "Yes";
            button_Yes.UseVisualStyleBackColor = true;
            button_Yes.Click += btnYes_Click;
            // 
            // button_No
            // 
            button_No.Location = new Point(3, 74);
            button_No.Name = "button_No";
            button_No.Size = new Size(75, 23);
            button_No.TabIndex = 2;
            button_No.Text = "No";
            button_No.UseVisualStyleBackColor = true;
            button_No.Click += btnNo_Click;
            // 
            // label_Message
            // 
            label_Message.AutoSize = true;
            label_Message.Location = new Point(3, 35);
            label_Message.Name = "label_Message";
            label_Message.Size = new Size(150, 15);
            label_Message.TabIndex = 1;
            label_Message.Text = "lorem ipsum dolor sit amet";
            // 
            // label_Title
            // 
            label_Title.AutoSize = true;
            label_Title.Location = new Point(3, 0);
            label_Title.Name = "label_Title";
            label_Title.Size = new Size(52, 15);
            label_Title.TabIndex = 0;
            label_Title.Text = "Warning";
            // 
            // ConfirmPanel
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panelBox);
            Name = "ConfirmPanel";
            Size = new Size(206, 150);
            panelBox.ResumeLayout(false);
            panelBox.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelBox;
        private Button button_Yes;
        private Button button_No;
        private Label label_Message;
        private Label label_Title;
    }
}
