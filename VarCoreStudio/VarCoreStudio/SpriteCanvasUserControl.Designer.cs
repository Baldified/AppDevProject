namespace VarCoreStudio
{
    partial class SpriteCanvasUserControl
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
            if (disposing)
            {
                g?.Dispose();
                drawing?.Dispose();
                components?.Dispose();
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SpriteCanvasUserControl));
            this.spriteCanvasPictureBox = new System.Windows.Forms.PictureBox();
            this.saveButton = new System.Windows.Forms.Button();
            this.fileNameLabel = new System.Windows.Forms.Label();
            this.fileNameTextBox = new System.Windows.Forms.TextBox();
            this.formatComboBox = new System.Windows.Forms.ComboBox();
            this.formatLabel = new System.Windows.Forms.Label();
            this.clearButton = new System.Windows.Forms.Button();
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.colorToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.backgroundToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.whiteBackgroundMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.blackBackgroundMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.transparentBackgroundMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.removeButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.spriteCanvasPictureBox)).BeginInit();
            this.menuStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // spriteCanvasPictureBox
            // 
            resources.ApplyResources(this.spriteCanvasPictureBox, "spriteCanvasPictureBox");
            this.spriteCanvasPictureBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.spriteCanvasPictureBox.Name = "spriteCanvasPictureBox";
            this.spriteCanvasPictureBox.TabStop = false;
            this.spriteCanvasPictureBox.MouseDown += new System.Windows.Forms.MouseEventHandler(this.spriteCanvasPictureBox_MouseDown);
            this.spriteCanvasPictureBox.MouseMove += new System.Windows.Forms.MouseEventHandler(this.spriteCanvasPictureBox_MouseMove);
            this.spriteCanvasPictureBox.MouseUp += new System.Windows.Forms.MouseEventHandler(this.spriteCanvasPictureBox_MouseUp);
            // 
            // saveButton
            // 
            resources.ApplyResources(this.saveButton, "saveButton");
            this.saveButton.Name = "saveButton";
            this.saveButton.UseVisualStyleBackColor = true;
            this.saveButton.Click += new System.EventHandler(this.saveButton_Click);
            // 
            // fileNameLabel
            // 
            resources.ApplyResources(this.fileNameLabel, "fileNameLabel");
            this.fileNameLabel.Name = "fileNameLabel";
            // 
            // fileNameTextBox
            // 
            resources.ApplyResources(this.fileNameTextBox, "fileNameTextBox");
            this.fileNameTextBox.Name = "fileNameTextBox";
            // 
            // formatComboBox
            // 
            resources.ApplyResources(this.formatComboBox, "formatComboBox");
            this.formatComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.formatComboBox.FormattingEnabled = true;
            this.formatComboBox.Items.AddRange(new object[] {
            resources.GetString("formatComboBox.Items"),
            resources.GetString("formatComboBox.Items1"),
            resources.GetString("formatComboBox.Items2"),
            resources.GetString("formatComboBox.Items3")});
            this.formatComboBox.Name = "formatComboBox";
            this.formatComboBox.SelectedIndexChanged += new System.EventHandler(this.formatComboBox_SelectedIndexChanged);
            // 
            // formatLabel
            // 
            resources.ApplyResources(this.formatLabel, "formatLabel");
            this.formatLabel.Name = "formatLabel";
            // 
            // clearButton
            // 
            resources.ApplyResources(this.clearButton, "clearButton");
            this.clearButton.Name = "clearButton";
            this.clearButton.UseVisualStyleBackColor = true;
            this.clearButton.Click += new System.EventHandler(this.clearButton_Click);
            // 
            // menuStrip
            // 
            resources.ApplyResources(this.menuStrip, "menuStrip");
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.colorToolStripMenuItem,
            this.backgroundToolStripMenuItem});
            this.menuStrip.Name = "menuStrip";
            // 
            // colorToolStripMenuItem
            // 
            resources.ApplyResources(this.colorToolStripMenuItem, "colorToolStripMenuItem");
            this.colorToolStripMenuItem.Name = "colorToolStripMenuItem";
            this.colorToolStripMenuItem.Click += new System.EventHandler(this.colorToolStripMenuItem_Click);
            // 
            // backgroundToolStripMenuItem
            // 
            resources.ApplyResources(this.backgroundToolStripMenuItem, "backgroundToolStripMenuItem");
            this.backgroundToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.whiteBackgroundMenuItem,
            this.blackBackgroundMenuItem,
            this.transparentBackgroundMenuItem});
            this.backgroundToolStripMenuItem.Name = "backgroundToolStripMenuItem";
            // 
            // whiteBackgroundMenuItem
            // 
            resources.ApplyResources(this.whiteBackgroundMenuItem, "whiteBackgroundMenuItem");
            this.whiteBackgroundMenuItem.Name = "whiteBackgroundMenuItem";
            this.whiteBackgroundMenuItem.Click += new System.EventHandler(this.whiteBackgroundMenuItem_Click);
            // 
            // blackBackgroundMenuItem
            // 
            resources.ApplyResources(this.blackBackgroundMenuItem, "blackBackgroundMenuItem");
            this.blackBackgroundMenuItem.Name = "blackBackgroundMenuItem";
            this.blackBackgroundMenuItem.Click += new System.EventHandler(this.blackBackgroundMenuItem_Click);
            // 
            // transparentBackgroundMenuItem
            // 
            resources.ApplyResources(this.transparentBackgroundMenuItem, "transparentBackgroundMenuItem");
            this.transparentBackgroundMenuItem.Name = "transparentBackgroundMenuItem";
            this.transparentBackgroundMenuItem.Click += new System.EventHandler(this.transparentBackgroundMenuItem_Click);
            // 
            // removeButton
            // 
            resources.ApplyResources(this.removeButton, "removeButton");
            this.removeButton.Name = "removeButton";
            this.removeButton.UseVisualStyleBackColor = true;
            this.removeButton.Click += new System.EventHandler(this.removeButton_Click);
            // 
            // SpriteCanvasUserControl
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.removeButton);
            this.Controls.Add(this.clearButton);
            this.Controls.Add(this.formatLabel);
            this.Controls.Add(this.formatComboBox);
            this.Controls.Add(this.fileNameTextBox);
            this.Controls.Add(this.fileNameLabel);
            this.Controls.Add(this.saveButton);
            this.Controls.Add(this.spriteCanvasPictureBox);
            this.Controls.Add(this.menuStrip);
            this.Name = "SpriteCanvasUserControl";
            ((System.ComponentModel.ISupportInitialize)(this.spriteCanvasPictureBox)).EndInit();
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox spriteCanvasPictureBox;
        private System.Windows.Forms.Button saveButton;
        private System.Windows.Forms.Label fileNameLabel;
        private System.Windows.Forms.TextBox fileNameTextBox;
        private System.Windows.Forms.ComboBox formatComboBox;
        private System.Windows.Forms.Label formatLabel;
        private System.Windows.Forms.Button clearButton;
        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem colorToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem backgroundToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem whiteBackgroundMenuItem;
        private System.Windows.Forms.ToolStripMenuItem blackBackgroundMenuItem;
        private System.Windows.Forms.ToolStripMenuItem transparentBackgroundMenuItem;
        private System.Windows.Forms.Button removeButton;
    }
}
