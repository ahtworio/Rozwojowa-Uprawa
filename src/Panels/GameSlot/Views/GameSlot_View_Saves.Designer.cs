namespace Rozwojowa_Uprawa.src.Panels.GameSlot.Views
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
            label_Recent = new Label();
            label_Manual = new Label();
            panel_Recent = new Panel();
            panel_Auto = new Panel();
            flow_Manual = new FlowLayoutPanel();
            button_Overview = new Button();
            panel_Pager = new TableLayoutPanel();
            button_PagePrev = new Button();
            button_PageNext = new Button();
            label_Page = new Label();
            panel_Saves.SuspendLayout();
            panel_Pager.SuspendLayout();
            SuspendLayout();
            // 
            // panel_Saves
            // 
            panel_Saves.ColumnCount = 1;
            panel_Saves.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            panel_Saves.Controls.Add(label_Slot, 0, 0);
            panel_Saves.Controls.Add(label_Recent, 0, 1);
            panel_Saves.Controls.Add(label_Manual, 0, 4);
            panel_Saves.Controls.Add(panel_Recent, 0, 2);
            panel_Saves.Controls.Add(panel_Auto, 0, 3);
            panel_Saves.Controls.Add(flow_Manual, 0, 5);
            panel_Saves.Controls.Add(button_Overview, 0, 7);
            panel_Saves.Controls.Add(panel_Pager, 0, 6);
            panel_Saves.Dock = DockStyle.Fill;
            panel_Saves.Location = new Point(0, 0);
            panel_Saves.Name = "panel_Saves";
            panel_Saves.RowCount = 8;
            panel_Saves.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            panel_Saves.RowStyles.Add(new RowStyle());
            panel_Saves.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            panel_Saves.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            panel_Saves.RowStyles.Add(new RowStyle());
            panel_Saves.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            panel_Saves.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            panel_Saves.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            panel_Saves.Size = new Size(340, 470);
            panel_Saves.TabIndex = 0;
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
            label_Slot.TabIndex = 0;
            label_Slot.Text = "Slot {0} - Saves";
            label_Slot.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label_Recent
            // 
            label_Recent.AutoSize = true;
            label_Recent.Dock = DockStyle.Bottom;
            label_Recent.Location = new Point(3, 40);
            label_Recent.Name = "label_Recent";
            label_Recent.Size = new Size(334, 15);
            label_Recent.TabIndex = 2;
            label_Recent.Text = "Recent";
            // 
            // label_Manual
            // 
            label_Manual.AutoSize = true;
            label_Manual.Dock = DockStyle.Bottom;
            label_Manual.Location = new Point(3, 143);
            label_Manual.Name = "label_Manual";
            label_Manual.Size = new Size(334, 15);
            label_Manual.TabIndex = 3;
            label_Manual.Text = "Manual Saves";
            // 
            // panel_Recent
            // 
            panel_Recent.Dock = DockStyle.Fill;
            panel_Recent.Location = new Point(3, 58);
            panel_Recent.Name = "panel_Recent";
            panel_Recent.Size = new Size(334, 38);
            panel_Recent.TabIndex = 4;
            // 
            // panel_Auto
            // 
            panel_Auto.Dock = DockStyle.Fill;
            panel_Auto.Location = new Point(3, 102);
            panel_Auto.Name = "panel_Auto";
            panel_Auto.Size = new Size(334, 38);
            panel_Auto.TabIndex = 5;
            // 
            // flow_Manual
            // 
            flow_Manual.Dock = DockStyle.Fill;
            flow_Manual.FlowDirection = FlowDirection.TopDown;
            flow_Manual.Location = new Point(3, 161);
            flow_Manual.Name = "flow_Manual";
            flow_Manual.Size = new Size(334, 236);
            flow_Manual.TabIndex = 6;
            flow_Manual.WrapContents = false;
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
            // panel_Pager
            // 
            panel_Pager.ColumnCount = 3;
            panel_Pager.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 40F));
            panel_Pager.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            panel_Pager.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 40F));
            panel_Pager.Controls.Add(button_PagePrev, 0, 0);
            panel_Pager.Controls.Add(button_PageNext, 2, 0);
            panel_Pager.Controls.Add(label_Page, 1, 0);
            panel_Pager.Dock = DockStyle.Fill;
            panel_Pager.Location = new Point(3, 403);
            panel_Pager.Name = "panel_Pager";
            panel_Pager.RowCount = 1;
            panel_Pager.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            panel_Pager.Size = new Size(334, 24);
            panel_Pager.TabIndex = 7;
            // 
            // button_PagePrev
            // 
            button_PagePrev.Dock = DockStyle.Fill;
            button_PagePrev.Location = new Point(0, 0);
            button_PagePrev.Margin = new Padding(0);
            button_PagePrev.Name = "button_PagePrev";
            button_PagePrev.Size = new Size(40, 24);
            button_PagePrev.TabIndex = 0;
            button_PagePrev.Text = "<";
            button_PagePrev.UseVisualStyleBackColor = true;
            button_PagePrev.Click += btnPagePrev_Click;
            // 
            // button_PageNext
            // 
            button_PageNext.Dock = DockStyle.Fill;
            button_PageNext.Location = new Point(294, 0);
            button_PageNext.Margin = new Padding(0);
            button_PageNext.Name = "button_PageNext";
            button_PageNext.Size = new Size(40, 24);
            button_PageNext.TabIndex = 1;
            button_PageNext.Text = ">";
            button_PageNext.UseVisualStyleBackColor = true;
            button_PageNext.Click += btnPageNext_Click;
            // 
            // label_Page
            // 
            label_Page.AutoSize = true;
            label_Page.Dock = DockStyle.Fill;
            label_Page.Location = new Point(43, 0);
            label_Page.Name = "label_Page";
            label_Page.Size = new Size(248, 24);
            label_Page.TabIndex = 2;
            label_Page.Text = "page {0}/{1}";
            label_Page.TextAlign = ContentAlignment.MiddleCenter;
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
            panel_Pager.ResumeLayout(false);
            panel_Pager.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel panel_Saves;
        private Label label_Slot;
        private Button button_Overview;
        private Label label_Recent;
        private Label label_Manual;
        private Panel panel_Recent;
        private Panel panel_Auto;
        private FlowLayoutPanel flow_Manual;
        private TableLayoutPanel panel_Pager;
        private Button button_PagePrev;
        private Button button_PageNext;
        private Label label_Page;
    }
}
