namespace Rozwojowa_Uprawa.src.Panels
{
    partial class MessagePanel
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
            label_Message = new Label();
            button_OK = new Button();
            label_Title = new Label();
            panel_Box.SuspendLayout();
            SuspendLayout();
            // 
            // panel_Box
            // 
            panel_Box.Controls.Add(label_Message);
            panel_Box.Controls.Add(label_Title);
            panel_Box.Controls.Add(button_OK);
            panel_Box.Location = new Point(3, 3);
            panel_Box.Name = "panel_Box";
            panel_Box.Size = new Size(320, 240);
            panel_Box.TabIndex = 0;
            // 
            // label_Message
            // 
            label_Message.Dock = DockStyle.Fill;
            label_Message.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label_Message.Location = new Point(0, 33);
            label_Message.Name = "label_Message";
            label_Message.Size = new Size(320, 184);
            label_Message.TabIndex = 1;
            label_Message.Text = "Lorem ipsum dolor sit amet";
            label_Message.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // button_OK
            // 
            button_OK.Dock = DockStyle.Bottom;
            button_OK.Location = new Point(0, 217);
            button_OK.Name = "button_OK";
            button_OK.Size = new Size(320, 23);
            button_OK.TabIndex = 0;
            button_OK.Text = "OK";
            button_OK.UseVisualStyleBackColor = true;
            button_OK.Click += btnOK_Click;
            // 
            // label_Title
            // 
            label_Title.Dock = DockStyle.Top;
            label_Title.Font = new Font("Segoe UI", 16F);
            label_Title.Location = new Point(0, 0);
            label_Title.Name = "label_Title";
            label_Title.Size = new Size(320, 33);
            label_Title.TabIndex = 2;
            label_Title.Text = "Title";
            label_Title.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // MessagePanel
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel_Box);
            Name = "MessagePanel";
            Size = new Size(326, 246);
            UseBackdrop = true;
            panel_Box.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel_Box;
        private Label label_Message;
        private Button button_OK;
        private Label label_Title;
    }
}
