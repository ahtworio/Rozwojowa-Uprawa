namespace Rozwojowa_Uprawa.src.Panels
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
            button_Yes = new Button();
            button_No = new Button();
            label_Title = new Label();
            tablePanelBox = new TableLayoutPanel();
            label_Message = new Label();
            tablePanelBox.SuspendLayout();
            SuspendLayout();
            // 
            // button_Yes
            // 
            button_Yes.Dock = DockStyle.Right;
            button_Yes.Location = new Point(121, 39);
            button_Yes.Margin = new Padding(4);
            button_Yes.Name = "button_Yes";
            button_Yes.Size = new Size(75, 22);
            button_Yes.TabIndex = 3;
            button_Yes.Text = "Yes";
            button_Yes.UseVisualStyleBackColor = true;
            button_Yes.Click += btnYes_Click;
            // 
            // button_No
            // 
            button_No.Dock = DockStyle.Left;
            button_No.Location = new Point(4, 39);
            button_No.Margin = new Padding(4);
            button_No.Name = "button_No";
            button_No.Size = new Size(75, 22);
            button_No.TabIndex = 2;
            button_No.Text = "No";
            button_No.UseVisualStyleBackColor = true;
            button_No.Click += btnNo_Click;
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
            // tablePanelBox
            // 
            tablePanelBox.Anchor = AnchorStyles.None;
            tablePanelBox.AutoSize = true;
            tablePanelBox.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tablePanelBox.ColumnCount = 2;
            tablePanelBox.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tablePanelBox.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tablePanelBox.Controls.Add(label_Title, 0, 0);
            tablePanelBox.Controls.Add(button_No, 0, 2);
            tablePanelBox.Controls.Add(label_Message, 0, 1);
            tablePanelBox.Controls.Add(button_Yes, 1, 2);
            tablePanelBox.Location = new Point(3, 53);
            tablePanelBox.MinimumSize = new Size(200, 0);
            tablePanelBox.Name = "tablePanelBox";
            tablePanelBox.RowCount = 3;
            tablePanelBox.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tablePanelBox.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tablePanelBox.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tablePanelBox.Size = new Size(200, 65);
            tablePanelBox.TabIndex = 4;
            // 
            // label_Message
            // 
            label_Message.AutoSize = true;
            tablePanelBox.SetColumnSpan(label_Message, 2);
            label_Message.Dock = DockStyle.Fill;
            label_Message.Location = new Point(3, 20);
            label_Message.Name = "label_Message";
            label_Message.Size = new Size(194, 15);
            label_Message.TabIndex = 4;
            label_Message.Text = "lorem ipsum dolor sit amet";
            label_Message.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ConfirmPanel
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tablePanelBox);
            Name = "ConfirmPanel";
            Size = new Size(206, 150);
            tablePanelBox.ResumeLayout(false);
            tablePanelBox.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button button_Yes;
        private Button button_No;
        private Label label_Title;
        private TableLayoutPanel tablePanelBox;
        private Label label_Message;
    }
}
