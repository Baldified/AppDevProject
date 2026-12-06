namespace VarCoreStudio
{
    partial class VarCoreStudio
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

        private void InitializeComponent()
        {
            this.spriteCanvasPanel = new System.Windows.Forms.Panel();
            this.assetPanel = new System.Windows.Forms.Panel();
            this.docPanel = new System.Windows.Forms.Panel();
            this.converterPanel = new System.Windows.Forms.Panel();
            this.audioPanel = new System.Windows.Forms.Panel();
            this.docButton = new System.Windows.Forms.Button();
            this.converterButton = new System.Windows.Forms.Button();
            this.audioButton = new System.Windows.Forms.Button();
            this.assetButton = new System.Windows.Forms.Button();
            this.spritesButton = new System.Windows.Forms.Button();
            this.spriteCanvasUserControl1 = new VarCoreStudio.SpriteCanvasUserControl();
            this.assetLibUserControl1 = new VarCoreStudio.AssetLibUserControl();
            this.spriteCanvasPanel.SuspendLayout();
            this.assetPanel.SuspendLayout();
            this.docPanel.SuspendLayout();
            this.converterPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // spriteCanvasPanel
            // 
            this.spriteCanvasPanel.Controls.Add(this.spriteCanvasUserControl1);
            this.spriteCanvasPanel.Location = new System.Drawing.Point(98, 12);
            this.spriteCanvasPanel.Name = "spriteCanvasPanel";
            this.spriteCanvasPanel.Size = new System.Drawing.Size(50, 39);
            this.spriteCanvasPanel.TabIndex = 17;
            // 
            // assetPanel
            // 
            this.assetPanel.Controls.Add(this.assetLibUserControl1);
            this.assetPanel.Location = new System.Drawing.Point(98, 12);
            this.assetPanel.Name = "assetPanel";
            this.assetPanel.Size = new System.Drawing.Size(86, 84);
            this.assetPanel.TabIndex = 16;
            // 
            // docPanel
            // 
            this.docPanel.Controls.Add(this.converterPanel);
            this.docPanel.Location = new System.Drawing.Point(99, 12);
            this.docPanel.Name = "docPanel";
            this.docPanel.Size = new System.Drawing.Size(625, 481);
            this.docPanel.TabIndex = 15;
            // 
            // converterPanel
            // 
            this.converterPanel.Controls.Add(this.audioPanel);
            this.converterPanel.Location = new System.Drawing.Point(0, 0);
            this.converterPanel.Name = "converterPanel";
            this.converterPanel.Size = new System.Drawing.Size(170, 174);
            this.converterPanel.TabIndex = 6;
            // 
            // audioPanel
            // 
            this.audioPanel.Location = new System.Drawing.Point(0, 0);
            this.audioPanel.Name = "audioPanel";
            this.audioPanel.Size = new System.Drawing.Size(120, 129);
            this.audioPanel.TabIndex = 7;
            // 
            // docButton
            // 
            this.docButton.Location = new System.Drawing.Point(2, 192);
            this.docButton.Name = "docButton";
            this.docButton.Size = new System.Drawing.Size(90, 39);
            this.docButton.TabIndex = 14;
            this.docButton.Text = "Documentation";
            this.docButton.UseVisualStyleBackColor = true;
            this.docButton.Click += new System.EventHandler(this.docButton_Click);
            // 
            // converterButton
            // 
            this.converterButton.Location = new System.Drawing.Point(2, 147);
            this.converterButton.Name = "converterButton";
            this.converterButton.Size = new System.Drawing.Size(90, 39);
            this.converterButton.TabIndex = 13;
            this.converterButton.Text = "Sprite/Tilesheet Converter";
            this.converterButton.UseVisualStyleBackColor = true;
            this.converterButton.Click += new System.EventHandler(this.converterButton_Click);
            // 
            // audioButton
            // 
            this.audioButton.Location = new System.Drawing.Point(2, 102);
            this.audioButton.Name = "audioButton";
            this.audioButton.Size = new System.Drawing.Size(90, 39);
            this.audioButton.TabIndex = 12;
            this.audioButton.Text = "Audio Editor";
            this.audioButton.UseVisualStyleBackColor = true;
            this.audioButton.Click += new System.EventHandler(this.audioButton_Click);
            // 
            // assetButton
            // 
            this.assetButton.Location = new System.Drawing.Point(2, 57);
            this.assetButton.Name = "assetButton";
            this.assetButton.Size = new System.Drawing.Size(90, 39);
            this.assetButton.TabIndex = 11;
            this.assetButton.Text = "Asset Library";
            this.assetButton.UseVisualStyleBackColor = true;
            this.assetButton.Click += new System.EventHandler(this.assetButton_Click);
            // 
            // spritesButton
            // 
            this.spritesButton.Location = new System.Drawing.Point(2, 12);
            this.spritesButton.Name = "spritesButton";
            this.spritesButton.Size = new System.Drawing.Size(90, 39);
            this.spritesButton.TabIndex = 10;
            this.spritesButton.Text = "Sprites Canvas";
            this.spritesButton.UseVisualStyleBackColor = true;
            this.spritesButton.Click += new System.EventHandler(this.spritesButton_Click);
            // 
            // spriteCanvasUserControl1
            // 
            this.spriteCanvasUserControl1.Location = new System.Drawing.Point(0, 0);
            this.spriteCanvasUserControl1.Name = "spriteCanvasUserControl1";
            this.spriteCanvasUserControl1.Size = new System.Drawing.Size(624, 415);
            this.spriteCanvasUserControl1.TabIndex = 0;
            // 
            // assetLibUserControl1
            // 
            this.assetLibUserControl1.Location = new System.Drawing.Point(0, 0);
            this.assetLibUserControl1.Name = "assetLibUserControl1";
            this.assetLibUserControl1.Size = new System.Drawing.Size(652, 505);
            this.assetLibUserControl1.TabIndex = 0;
            // 
            // VarCoreStudio
            // 
            this.ClientSize = new System.Drawing.Size(736, 505);
            this.Controls.Add(this.spriteCanvasPanel);
            this.Controls.Add(this.assetPanel);
            this.Controls.Add(this.docPanel);
            this.Controls.Add(this.docButton);
            this.Controls.Add(this.converterButton);
            this.Controls.Add(this.audioButton);
            this.Controls.Add(this.assetButton);
            this.Controls.Add(this.spritesButton);
            this.Name = "VarCoreStudio";
            this.spriteCanvasPanel.ResumeLayout(false);
            this.assetPanel.ResumeLayout(false);
            this.docPanel.ResumeLayout(false);
            this.converterPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel spriteCanvasPanel;
        private System.Windows.Forms.Panel assetPanel;
        private System.Windows.Forms.Panel docPanel;
        private System.Windows.Forms.Panel converterPanel;
        private System.Windows.Forms.Panel audioPanel;
        private System.Windows.Forms.Button docButton;
        private System.Windows.Forms.Button converterButton;
        private System.Windows.Forms.Button audioButton;
        private System.Windows.Forms.Button assetButton;
        private System.Windows.Forms.Button spritesButton;
        private VarCoreStudio.SpriteCanvasUserControl spriteCanvasUserControl1;
        private VarCoreStudio.AssetLibUserControl assetLibUserControl1;
    }
}

