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
            this.spriteCanvasPictureBox = new System.Windows.Forms.PictureBox();
            this.saveButton = new System.Windows.Forms.Button();
            this.fileNameLabel = new System.Windows.Forms.Label();
            this.fileNameTextBox = new System.Windows.Forms.TextBox();
            this.formatComboBox = new System.Windows.Forms.ComboBox();
            this.formatLabel = new System.Windows.Forms.Label();
            this.clearButton = new System.Windows.Forms.Button();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.colorToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.blackColorMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.redColorMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.greenColorMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.blueColorMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.purpleColorMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.yellowColorMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.backgroundToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.whiteBackgroundMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.blackBackgroundMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.whiteColorMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.transparentBackgroundMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.spriteCanvasPictureBox)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // spriteCanvasPictureBox
            // 
            this.spriteCanvasPictureBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.spriteCanvasPictureBox.Location = new System.Drawing.Point(3, 27);
            this.spriteCanvasPictureBox.Name = "spriteCanvasPictureBox";
            this.spriteCanvasPictureBox.Size = new System.Drawing.Size(618, 327);
            this.spriteCanvasPictureBox.TabIndex = 0;
            this.spriteCanvasPictureBox.TabStop = false;
            this.spriteCanvasPictureBox.MouseDown += new System.Windows.Forms.MouseEventHandler(this.spriteCanvasPictureBox_MouseDown);
            this.spriteCanvasPictureBox.MouseMove += new System.Windows.Forms.MouseEventHandler(this.spriteCanvasPictureBox_MouseMove);
            this.spriteCanvasPictureBox.MouseUp += new System.Windows.Forms.MouseEventHandler(this.spriteCanvasPictureBox_MouseUp);
            // 
            // saveButton
            // 
            this.saveButton.Location = new System.Drawing.Point(80, 373);
            this.saveButton.Name = "saveButton";
            this.saveButton.Size = new System.Drawing.Size(62, 36);
            this.saveButton.TabIndex = 1;
            this.saveButton.Text = "Save";
            this.saveButton.UseVisualStyleBackColor = true;
            this.saveButton.Click += new System.EventHandler(this.saveButton_Click);
            // 
            // fileNameLabel
            // 
            this.fileNameLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.fileNameLabel.Location = new System.Drawing.Point(190, 383);
            this.fileNameLabel.Name = "fileNameLabel";
            this.fileNameLabel.Size = new System.Drawing.Size(74, 18);
            this.fileNameLabel.TabIndex = 0;
            this.fileNameLabel.Text = "File Name :";
            // 
            // fileNameTextBox
            // 
            this.fileNameTextBox.Location = new System.Drawing.Point(270, 382);
            this.fileNameTextBox.Name = "fileNameTextBox";
            this.fileNameTextBox.Size = new System.Drawing.Size(148, 20);
            this.fileNameTextBox.TabIndex = 2;
            this.fileNameTextBox.TextChanged += new System.EventHandler(this.fileNameTextBox_TextChanged);
            // 
            // formatComboBox
            // 
            this.formatComboBox.FormattingEnabled = true;
            this.formatComboBox.Items.AddRange(new object[] {
            "png",
            "jpeg",
            "bitmap"});
            this.formatComboBox.Location = new System.Drawing.Point(492, 382);
            this.formatComboBox.Name = "formatComboBox";
            this.formatComboBox.Size = new System.Drawing.Size(121, 21);
            this.formatComboBox.TabIndex = 4;
            this.formatComboBox.SelectedIndexChanged += new System.EventHandler(this.formatComboBox_SelectedIndexChanged);
            // 
            // formatLabel
            // 
            this.formatLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.formatLabel.Location = new System.Drawing.Point(431, 383);
            this.formatLabel.Name = "formatLabel";
            this.formatLabel.Size = new System.Drawing.Size(55, 18);
            this.formatLabel.TabIndex = 5;
            this.formatLabel.Text = "Format :";
            // 
            // clearButton
            // 
            this.clearButton.Location = new System.Drawing.Point(5, 373);
            this.clearButton.Name = "clearButton";
            this.clearButton.Size = new System.Drawing.Size(58, 36);
            this.clearButton.TabIndex = 6;
            this.clearButton.Text = "Clear";
            this.clearButton.UseVisualStyleBackColor = true;
            this.clearButton.Click += new System.EventHandler(this.clearButton_Click);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.colorToolStripMenuItem,
            this.backgroundToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(624, 24);
            this.menuStrip1.TabIndex = 7;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // colorToolStripMenuItem
            // 
            this.colorToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.blackColorMenuItem,
            this.whiteColorMenuItem,
            this.redColorMenuItem,
            this.greenColorMenuItem,
            this.blueColorMenuItem,
            this.purpleColorMenuItem,
            this.yellowColorMenuItem});
            this.colorToolStripMenuItem.Name = "colorToolStripMenuItem";
            this.colorToolStripMenuItem.Size = new System.Drawing.Size(48, 20);
            this.colorToolStripMenuItem.Text = "&Color";
            // 
            // blackColorMenuItem
            // 
            this.blackColorMenuItem.Name = "blackColorMenuItem";
            this.blackColorMenuItem.Size = new System.Drawing.Size(180, 22);
            this.blackColorMenuItem.Text = "&Black";
            this.blackColorMenuItem.Click += new System.EventHandler(this.blackColorMenuItem_Click);
            // 
            // redColorMenuItem
            // 
            this.redColorMenuItem.Name = "redColorMenuItem";
            this.redColorMenuItem.Size = new System.Drawing.Size(180, 22);
            this.redColorMenuItem.Text = "&Red";
            this.redColorMenuItem.Click += new System.EventHandler(this.redColorMenuItem_Click);
            // 
            // greenColorMenuItem
            // 
            this.greenColorMenuItem.Name = "greenColorMenuItem";
            this.greenColorMenuItem.Size = new System.Drawing.Size(180, 22);
            this.greenColorMenuItem.Text = "&Green";
            this.greenColorMenuItem.Click += new System.EventHandler(this.greenColorMenuItem_Click);
            // 
            // blueColorMenuItem
            // 
            this.blueColorMenuItem.Name = "blueColorMenuItem";
            this.blueColorMenuItem.Size = new System.Drawing.Size(180, 22);
            this.blueColorMenuItem.Text = "B&lue";
            this.blueColorMenuItem.Click += new System.EventHandler(this.blueColorMenuItem_Click);
            // 
            // purpleColorMenuItem
            // 
            this.purpleColorMenuItem.Name = "purpleColorMenuItem";
            this.purpleColorMenuItem.Size = new System.Drawing.Size(180, 22);
            this.purpleColorMenuItem.Text = "&Purple";
            this.purpleColorMenuItem.Click += new System.EventHandler(this.purpleColorMenuItem_Click);
            // 
            // yellowColorMenuItem
            // 
            this.yellowColorMenuItem.Name = "yellowColorMenuItem";
            this.yellowColorMenuItem.Size = new System.Drawing.Size(180, 22);
            this.yellowColorMenuItem.Text = "&Yellow";
            this.yellowColorMenuItem.Click += new System.EventHandler(this.yellowColorMenuItem_Click);
            // 
            // backgroundToolStripMenuItem
            // 
            this.backgroundToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.whiteBackgroundMenuItem,
            this.blackBackgroundMenuItem,
            this.transparentBackgroundMenuItem});
            this.backgroundToolStripMenuItem.Name = "backgroundToolStripMenuItem";
            this.backgroundToolStripMenuItem.Size = new System.Drawing.Size(83, 20);
            this.backgroundToolStripMenuItem.Text = "Background";
            // 
            // whiteBackgroundMenuItem
            // 
            this.whiteBackgroundMenuItem.Name = "whiteBackgroundMenuItem";
            this.whiteBackgroundMenuItem.Size = new System.Drawing.Size(180, 22);
            this.whiteBackgroundMenuItem.Text = "White";
            this.whiteBackgroundMenuItem.Click += new System.EventHandler(this.whiteBackgroundMenuItem_Click);
            // 
            // blackBackgroundMenuItem
            // 
            this.blackBackgroundMenuItem.Name = "blackBackgroundMenuItem";
            this.blackBackgroundMenuItem.Size = new System.Drawing.Size(180, 22);
            this.blackBackgroundMenuItem.Text = "Black";
            this.blackBackgroundMenuItem.Click += new System.EventHandler(this.blackBackgroundMenuItem_Click);
            // 
            // whiteColorMenuItem
            // 
            this.whiteColorMenuItem.Name = "whiteColorMenuItem";
            this.whiteColorMenuItem.Size = new System.Drawing.Size(180, 22);
            this.whiteColorMenuItem.Text = "&White";
            this.whiteColorMenuItem.Click += new System.EventHandler(this.whiteColorMenuItem_Click);
            // 
            // transparentBackgroundMenuItem
            // 
            this.transparentBackgroundMenuItem.Name = "transparentBackgroundMenuItem";
            this.transparentBackgroundMenuItem.Size = new System.Drawing.Size(180, 22);
            this.transparentBackgroundMenuItem.Text = "&Transparent";
            this.transparentBackgroundMenuItem.Click += new System.EventHandler(this.transparentBackgroundMenuItem_Click);
            // 
            // SpriteCanvasUserControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.clearButton);
            this.Controls.Add(this.formatLabel);
            this.Controls.Add(this.formatComboBox);
            this.Controls.Add(this.fileNameTextBox);
            this.Controls.Add(this.fileNameLabel);
            this.Controls.Add(this.saveButton);
            this.Controls.Add(this.spriteCanvasPictureBox);
            this.Controls.Add(this.menuStrip1);
            this.Name = "SpriteCanvasUserControl";
            this.Size = new System.Drawing.Size(624, 415);
            ((System.ComponentModel.ISupportInitialize)(this.spriteCanvasPictureBox)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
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
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem colorToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem blackColorMenuItem;
        private System.Windows.Forms.ToolStripMenuItem redColorMenuItem;
        private System.Windows.Forms.ToolStripMenuItem greenColorMenuItem;
        private System.Windows.Forms.ToolStripMenuItem blueColorMenuItem;
        private System.Windows.Forms.ToolStripMenuItem purpleColorMenuItem;
        private System.Windows.Forms.ToolStripMenuItem yellowColorMenuItem;
        private System.Windows.Forms.ToolStripMenuItem whiteColorMenuItem;
        private System.Windows.Forms.ToolStripMenuItem backgroundToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem whiteBackgroundMenuItem;
        private System.Windows.Forms.ToolStripMenuItem blackBackgroundMenuItem;
        private System.Windows.Forms.ToolStripMenuItem transparentBackgroundMenuItem;
    }
}
