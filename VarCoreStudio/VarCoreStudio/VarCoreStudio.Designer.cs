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
            this.spriteCanvasUserControl = new SpriteCanvasUserControl();
            this.homePanel = new System.Windows.Forms.Panel();
            this.homeUserControl = new HomeUserControl();
            this.assetPanel = new System.Windows.Forms.Panel();
            this.assetLibUserControl = new AssetLibUserControl();
            this.docPanel = new System.Windows.Forms.Panel();
            this.converterPanel = new System.Windows.Forms.Panel();
            this.audioPanel = new System.Windows.Forms.Panel();
            this.audioEditor1 = new AudioEditor();
            this.docButton = new System.Windows.Forms.Button();
            this.converterButton = new System.Windows.Forms.Button();
            this.audioButton = new System.Windows.Forms.Button();
            this.assetButton = new System.Windows.Forms.Button();
            this.spritesButton = new System.Windows.Forms.Button();
            this.homeButton = new System.Windows.Forms.Button();
            this.tabPanel = new System.Windows.Forms.Panel();
            this.languageLabel = new System.Windows.Forms.Label();
            this.languageComboBox = new System.Windows.Forms.ComboBox();
            this.mainPanel = new System.Windows.Forms.Panel();
            this.object_a772e2e2_83eb_4d99_b6b4_711e062d4da1 = new HomeUserControl();
            this.object_0c5900d7_5e34_45b9_ae16_66a4779e504e = new HomeUserControl();
            this.spriteConverter1 = new SpriteConverter();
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
            // spriteCanvasUserControl
            // 
            this.spriteCanvasUserControl.Location = new System.Drawing.Point(0, 0);
            this.spriteCanvasUserControl.Name = "spriteCanvasUserControl";
            this.spriteCanvasUserControl.Size = new System.Drawing.Size(624, 415);
            this.spriteCanvasUserControl.TabIndex = 19;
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
            // homeUserControl
            // 
            this.homeUserControl.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.homeUserControl.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.homeUserControl.Location = new System.Drawing.Point(-1, -1);
            this.homeUserControl.Name = "homeUserControl";
            this.homeUserControl.Size = new System.Drawing.Size(626, 504);
            this.homeUserControl.TabIndex = 0;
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
            // assetLibUserControl
            // 
            this.assetLibUserControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.assetLibUserControl.Location = new System.Drawing.Point(0, 0);
            this.assetLibUserControl.Name = "assetLibUserControl";
            this.assetLibUserControl.Size = new System.Drawing.Size(98, 501);
            this.assetLibUserControl.TabIndex = 0;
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
            this.converterPanel.Controls.Add(this.spriteConverter1);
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
            // audioEditor1
            // 
            this.audioEditor1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.audioEditor1.Location = new System.Drawing.Point(0, 0);
            this.audioEditor1.Name = "audioEditor1";
            this.audioEditor1.Size = new System.Drawing.Size(89, 502);
            this.audioEditor1.TabIndex = 0;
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
            this.tabPanel.Controls.Add(this.languageLabel);
            this.tabPanel.Controls.Add(this.languageComboBox);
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
            // languageLabel
            // 
            this.languageLabel.Location = new System.Drawing.Point(11, 284);
            this.languageLabel.Name = "languageLabel";
            this.languageLabel.Size = new System.Drawing.Size(71, 23);
            this.languageLabel.TabIndex = 8;
            this.languageLabel.Text = "Language";
            this.languageLabel.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            // 
            // languageComboBox
            // 
            this.languageComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.languageComboBox.FormattingEnabled = true;
            this.languageComboBox.Items.AddRange(new object[] {
            "English",
            "Français",
            "Español"});
            this.languageComboBox.Location = new System.Drawing.Point(10, 303);
            this.languageComboBox.Name = "languageComboBox";
            this.languageComboBox.Size = new System.Drawing.Size(72, 21);
            this.languageComboBox.TabIndex = 7;
            this.languageComboBox.SelectedIndexChanged += new System.EventHandler(this.languageComboBox_SelectedIndexChanged);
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
            // object_a772e2e2_83eb_4d99_b6b4_711e062d4da1
            // 
            this.object_a772e2e2_83eb_4d99_b6b4_711e062d4da1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.object_a772e2e2_83eb_4d99_b6b4_711e062d4da1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.object_a772e2e2_83eb_4d99_b6b4_711e062d4da1.Location = new System.Drawing.Point(-1, -1);
            this.object_a772e2e2_83eb_4d99_b6b4_711e062d4da1.Name = "object_a772e2e2_83eb_4d99_b6b4_711e062d4da1";
            this.object_a772e2e2_83eb_4d99_b6b4_711e062d4da1.Size = new System.Drawing.Size(650, 503);
            this.object_a772e2e2_83eb_4d99_b6b4_711e062d4da1.TabIndex = 0;
            // 
            // object_0c5900d7_5e34_45b9_ae16_66a4779e504e
            // 
            this.object_0c5900d7_5e34_45b9_ae16_66a4779e504e.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.object_0c5900d7_5e34_45b9_ae16_66a4779e504e.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.object_0c5900d7_5e34_45b9_ae16_66a4779e504e.Location = new System.Drawing.Point(-1, -1);
            this.object_0c5900d7_5e34_45b9_ae16_66a4779e504e.Name = "object_0c5900d7_5e34_45b9_ae16_66a4779e504e";
            this.object_0c5900d7_5e34_45b9_ae16_66a4779e504e.Size = new System.Drawing.Size(650, 503);
            this.object_0c5900d7_5e34_45b9_ae16_66a4779e504e.TabIndex = 0;
            // 
            // spriteConverter1
            // 
            this.spriteConverter1.Location = new System.Drawing.Point(0, 0);
            this.spriteConverter1.Name = "spriteConverter1";
            this.spriteConverter1.Padding = new System.Windows.Forms.Padding(10);
            this.spriteConverter1.Size = new System.Drawing.Size(625, 480);
            this.spriteConverter1.TabIndex = 0;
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
        private System.Windows.Forms.ComboBox languageComboBox;
        private HomeUserControl object_a772e2e2_83eb_4d99_b6b4_711e062d4da1;
        private HomeUserControl object_0c5900d7_5e34_45b9_ae16_66a4779e504e;
        private System.Windows.Forms.Label languageLabel;
        private SpriteConverter spriteConverter1;
    }
}

