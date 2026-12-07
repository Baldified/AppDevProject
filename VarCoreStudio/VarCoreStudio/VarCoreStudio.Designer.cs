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
            this.homePanel = new System.Windows.Forms.Panel();
            this.assetPanel = new System.Windows.Forms.Panel();
            this.docPanel = new System.Windows.Forms.Panel();
            this.converterPanel = new System.Windows.Forms.Panel();
            this.audioPanel = new System.Windows.Forms.Panel();
            this.docButton = new System.Windows.Forms.Button();
            this.converterButton = new System.Windows.Forms.Button();
            this.audioButton = new System.Windows.Forms.Button();
            this.assetButton = new System.Windows.Forms.Button();
            this.spritesButton = new System.Windows.Forms.Button();
            this.homeButton = new System.Windows.Forms.Button();
            this.tabPanel = new System.Windows.Forms.Panel();
            this.mainPanel = new System.Windows.Forms.Panel();
            this.homeUserControl = new HomeUserControl();
            this.spriteCanvasUserControl = new SpriteCanvasUserControl();
            this.spriteConverter = new SpriteConverter();
            this.audioEditor1 = new AudioEditor();
            this.assetLibUserControl = new AssetLibUserControl();
            this.spriteCanvasPanel.SuspendLayout();
            this.homePanel.SuspendLayout();
            this.assetPanel.SuspendLayout();
            this.converterPanel.SuspendLayout();
            this.audioPanel.SuspendLayout();
            this.tabPanel.SuspendLayout();
            this.mainPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // spriteCanvasPanel
            // 
            this.spriteCanvasPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.spriteCanvasPanel.Controls.Add(this.spriteCanvasUserControl);
            this.spriteCanvasPanel.Location = new System.Drawing.Point(83, 0);
            this.spriteCanvasPanel.Name = "spriteCanvasPanel";
            this.spriteCanvasPanel.Size = new System.Drawing.Size(98, 504);
            this.spriteCanvasPanel.TabIndex = 17;
            // 
            // homePanel
            // 
            this.homePanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.homePanel.Controls.Add(this.homeUserControl);
            this.homePanel.Location = new System.Drawing.Point(1, 0);
            this.homePanel.Name = "homePanel";
            this.homePanel.Size = new System.Drawing.Size(76, 504);
            this.homePanel.TabIndex = 18;
            // 
            // assetPanel
            // 
            this.assetPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.assetPanel.Controls.Add(this.assetLibUserControl);
            this.assetPanel.Location = new System.Drawing.Point(187, 1);
            this.assetPanel.Name = "assetPanel";
            this.assetPanel.Size = new System.Drawing.Size(100, 503);
            this.assetPanel.TabIndex = 16;
            // 
            // docPanel
            // 
            this.docPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.docPanel.Location = new System.Drawing.Point(496, 0);
            this.docPanel.Name = "docPanel";
            this.docPanel.Size = new System.Drawing.Size(107, 504);
            this.docPanel.TabIndex = 15;
            // 
            // converterPanel
            // 
            this.converterPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.converterPanel.Controls.Add(this.spriteConverter);
            this.converterPanel.Location = new System.Drawing.Point(390, 0);
            this.converterPanel.Name = "converterPanel";
            this.converterPanel.Size = new System.Drawing.Size(100, 504);
            this.converterPanel.TabIndex = 6;
            // 
            // audioPanel
            // 
            this.audioPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.audioPanel.Controls.Add(this.audioEditor1);
            this.audioPanel.Location = new System.Drawing.Point(293, 0);
            this.audioPanel.Name = "audioPanel";
            this.audioPanel.Size = new System.Drawing.Size(91, 504);
            this.audioPanel.TabIndex = 7;
            // 
            // docButton
            // 
            this.docButton.Location = new System.Drawing.Point(1, 228);
            this.docButton.Name = "docButton";
            this.docButton.Size = new System.Drawing.Size(88, 39);
            this.docButton.TabIndex = 6;
            this.docButton.Text = "Documentation";
            this.docButton.UseVisualStyleBackColor = true;
            this.docButton.Click += new System.EventHandler(this.docButton_Click);
            // 
            // converterButton
            // 
            this.converterButton.Location = new System.Drawing.Point(1, 183);
            this.converterButton.Name = "converterButton";
            this.converterButton.Size = new System.Drawing.Size(88, 39);
            this.converterButton.TabIndex = 5;
            this.converterButton.Text = "Sprite/Tilesheet Converter";
            this.converterButton.UseVisualStyleBackColor = true;
            this.converterButton.Click += new System.EventHandler(this.converterButton_Click);
            // 
            // audioButton
            // 
            this.audioButton.Location = new System.Drawing.Point(1, 138);
            this.audioButton.Name = "audioButton";
            this.audioButton.Size = new System.Drawing.Size(88, 39);
            this.audioButton.TabIndex = 4;
            this.audioButton.Text = "Audio Editor";
            this.audioButton.UseVisualStyleBackColor = true;
            this.audioButton.Click += new System.EventHandler(this.audioButton_Click);
            // 
            // assetButton
            // 
            this.assetButton.Location = new System.Drawing.Point(1, 93);
            this.assetButton.Name = "assetButton";
            this.assetButton.Size = new System.Drawing.Size(88, 39);
            this.assetButton.TabIndex = 3;
            this.assetButton.Text = "Asset Library";
            this.assetButton.UseVisualStyleBackColor = true;
            this.assetButton.Click += new System.EventHandler(this.assetButton_Click);
            // 
            // spritesButton
            // 
            this.spritesButton.Location = new System.Drawing.Point(1, 48);
            this.spritesButton.Name = "spritesButton";
            this.spritesButton.Size = new System.Drawing.Size(88, 39);
            this.spritesButton.TabIndex = 2;
            this.spritesButton.Text = "Sprites Canvas";
            this.spritesButton.UseVisualStyleBackColor = true;
            this.spritesButton.Click += new System.EventHandler(this.spritesButton_Click);
            // 
            // homeButton
            // 
            this.homeButton.Location = new System.Drawing.Point(0, 3);
            this.homeButton.Name = "homeButton";
            this.homeButton.Size = new System.Drawing.Size(88, 39);
            this.homeButton.TabIndex = 1;
            this.homeButton.Text = "Home";
            this.homeButton.UseVisualStyleBackColor = true;
            this.homeButton.Click += new System.EventHandler(this.homeButton_Click);
            // 
            // tabPanel
            // 
            this.tabPanel.AutoScroll = true;
            this.tabPanel.Controls.Add(this.homeButton);
            this.tabPanel.Controls.Add(this.spritesButton);
            this.tabPanel.Controls.Add(this.assetButton);
            this.tabPanel.Controls.Add(this.audioButton);
            this.tabPanel.Controls.Add(this.converterButton);
            this.tabPanel.Controls.Add(this.docButton);
            this.tabPanel.Location = new System.Drawing.Point(2, 1);
            this.tabPanel.Name = "tabPanel";
            this.tabPanel.Size = new System.Drawing.Size(90, 504);
            this.tabPanel.TabIndex = 19;
            // 
            // mainPanel
            // 
            this.mainPanel.Controls.Add(this.homePanel);
            this.mainPanel.Controls.Add(this.spriteCanvasPanel);
            this.mainPanel.Controls.Add(this.converterPanel);
            this.mainPanel.Controls.Add(this.audioPanel);
            this.mainPanel.Controls.Add(this.docPanel);
            this.mainPanel.Controls.Add(this.assetPanel);
            this.mainPanel.Location = new System.Drawing.Point(96, 1);
            this.mainPanel.Name = "mainPanel";
            this.mainPanel.Size = new System.Drawing.Size(644, 504);
            this.mainPanel.TabIndex = 20;
            // 
            // homeUserControl
            // 
            this.homeUserControl.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.homeUserControl.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.homeUserControl.Location = new System.Drawing.Point(-1, -1);
            this.homeUserControl.Name = "homeUserControl";
            this.homeUserControl.Size = new System.Drawing.Size(626, 504);
            this.homeUserControl.TabIndex = 0;
            // 
            // spriteCanvasUserControl
            // 
            this.spriteCanvasUserControl.Location = new System.Drawing.Point(0, 0);
            this.spriteCanvasUserControl.Name = "spriteCanvasUserControl";
            this.spriteCanvasUserControl.Size = new System.Drawing.Size(624, 415);
            this.spriteCanvasUserControl.TabIndex = 19;
            // 
            // spriteConverter
            // 
            this.spriteConverter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.spriteConverter.Location = new System.Drawing.Point(0, 0);
            this.spriteConverter.Name = "spriteConverter";
            this.spriteConverter.Padding = new System.Windows.Forms.Padding(10);
            this.spriteConverter.Size = new System.Drawing.Size(98, 502);
            this.spriteConverter.TabIndex = 0;
            // 
            // audioEditor1
            // 
            this.audioEditor1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.audioEditor1.Location = new System.Drawing.Point(0, 0);
            this.audioEditor1.Name = "audioEditor1";
            this.audioEditor1.Size = new System.Drawing.Size(89, 502);
            this.audioEditor1.TabIndex = 0;
            // 
            // assetLibUserControl
            // 
            this.assetLibUserControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.assetLibUserControl.Location = new System.Drawing.Point(0, 0);
            this.assetLibUserControl.Name = "assetLibUserControl";
            this.assetLibUserControl.Size = new System.Drawing.Size(98, 501);
            this.assetLibUserControl.TabIndex = 0;
            // 
            // VarCoreStudio
            // 
            this.ClientSize = new System.Drawing.Size(736, 505);
            this.Controls.Add(this.mainPanel);
            this.Controls.Add(this.tabPanel);
            this.Name = "VarCoreStudio";
            this.Load += new System.EventHandler(this.VarCoreStudio_Load);
            this.SizeChanged += new System.EventHandler(this.VarCoreStudio_SizeChanged);
            this.spriteCanvasPanel.ResumeLayout(false);
            this.homePanel.ResumeLayout(false);
            this.assetPanel.ResumeLayout(false);
            this.converterPanel.ResumeLayout(false);
            this.audioPanel.ResumeLayout(false);
            this.tabPanel.ResumeLayout(false);
            this.mainPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel spriteCanvasPanel;
        private System.Windows.Forms.Panel assetPanel;
        private System.Windows.Forms.Panel docPanel;
        private SpriteConverter spriteConverter;
        private System.Windows.Forms.Panel converterPanel;
        private System.Windows.Forms.Panel audioPanel;
        private System.Windows.Forms.Button docButton;
        private System.Windows.Forms.Button converterButton;
        private System.Windows.Forms.Button audioButton;
        private System.Windows.Forms.Button assetButton;
        private System.Windows.Forms.Button spritesButton;
        private System.Windows.Forms.Panel homePanel;
        private System.Windows.Forms.Button homeButton;
        private SpriteCanvasUserControl spriteCanvasUserControl;
        private HomeUserControl homeUserControl;
        private AssetLibUserControl assetLibUserControl;
        private System.Windows.Forms.Panel tabPanel;
        private System.Windows.Forms.Panel mainPanel;
        private AudioEditor audioEditor1;
    }
}

