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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(VarCoreStudio));
            this.spriteCanvasPanel = new System.Windows.Forms.Panel();
            this.homePanel = new System.Windows.Forms.Panel();
            this.assetPanel = new System.Windows.Forms.Panel();
            this.docPanel = new System.Windows.Forms.Panel();
            this.converterPanel = new System.Windows.Forms.Panel();
            this.spriteConverter1 = new SpriteConverter();
            this.audioPanel = new System.Windows.Forms.Panel();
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
            this.homeUserControl = new HomeUserControl();
            this.spriteCanvasUserControl = new SpriteCanvasUserControl();
            this.spriteConverter1 = new SpriteConverter();
            this.audioEditor1 = new AudioEditor();
            this.assetLibUserControl = new AssetLibUserControl();
            this.object_a772e2e2_83eb_4d99_b6b4_711e062d4da1 = new HomeUserControl();
            this.object_0c5900d7_5e34_45b9_ae16_66a4779e504e = new HomeUserControl();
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
            resources.ApplyResources(this.spriteCanvasPanel, "spriteCanvasPanel");
            this.spriteCanvasPanel.Name = "spriteCanvasPanel";
            // 
            // spriteCanvasUserControl
            // 
            resources.ApplyResources(this.spriteCanvasUserControl, "spriteCanvasUserControl");
            this.spriteCanvasUserControl.Name = "spriteCanvasUserControl";
            // 
            // homePanel
            // 
            this.homePanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.homePanel.Controls.Add(this.homeUserControl);
            resources.ApplyResources(this.homePanel, "homePanel");
            this.homePanel.Name = "homePanel";
            // 
            // homeUserControl
            // 
            this.homeUserControl.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.homeUserControl, "homeUserControl");
            this.homeUserControl.Name = "homeUserControl";
            // 
            // assetPanel
            // 
            this.assetPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.assetPanel.Controls.Add(this.assetLibUserControl);
            resources.ApplyResources(this.assetPanel, "assetPanel");
            this.assetPanel.Name = "assetPanel";
            // 
            // assetLibUserControl
            // 
            resources.ApplyResources(this.assetLibUserControl, "assetLibUserControl");
            this.assetLibUserControl.Name = "assetLibUserControl";
            // 
            // docPanel
            // 
            this.docPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.docPanel, "docPanel");
            this.docPanel.Name = "docPanel";
            // 
            // converterPanel
            // 
            this.converterPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.converterPanel.Controls.Add(this.spriteConverter1);
            resources.ApplyResources(this.converterPanel, "converterPanel");
            this.converterPanel.Name = "converterPanel";
            // 
            // spriteConverter1
            // 
            resources.ApplyResources(this.spriteConverter1, "spriteConverter1");
            this.spriteConverter1.Name = "spriteConverter1";
            // 
            // audioPanel
            // 
            this.audioPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.audioPanel.Controls.Add(this.audioEditor1);
            resources.ApplyResources(this.audioPanel, "audioPanel");
            this.audioPanel.Name = "audioPanel";
            // 
            // audioEditor1
            // 
            resources.ApplyResources(this.audioEditor1, "audioEditor1");
            this.audioEditor1.Name = "audioEditor1";
            // 
            // docButton
            // 
            resources.ApplyResources(this.docButton, "docButton");
            this.docButton.Name = "docButton";
            this.docButton.UseVisualStyleBackColor = true;
            this.docButton.Click += new System.EventHandler(this.docButton_Click);
            // 
            // converterButton
            // 
            resources.ApplyResources(this.converterButton, "converterButton");
            this.converterButton.Name = "converterButton";
            this.converterButton.UseVisualStyleBackColor = true;
            this.converterButton.Click += new System.EventHandler(this.converterButton_Click);
            // 
            // audioButton
            // 
            resources.ApplyResources(this.audioButton, "audioButton");
            this.audioButton.Name = "audioButton";
            this.audioButton.UseVisualStyleBackColor = true;
            this.audioButton.Click += new System.EventHandler(this.audioButton_Click);
            // 
            // assetButton
            // 
            resources.ApplyResources(this.assetButton, "assetButton");
            this.assetButton.Name = "assetButton";
            this.assetButton.UseVisualStyleBackColor = true;
            this.assetButton.Click += new System.EventHandler(this.assetButton_Click);
            // 
            // spritesButton
            // 
            resources.ApplyResources(this.spritesButton, "spritesButton");
            this.spritesButton.Name = "spritesButton";
            this.spritesButton.UseVisualStyleBackColor = true;
            this.spritesButton.Click += new System.EventHandler(this.spritesButton_Click);
            // 
            // homeButton
            // 
            resources.ApplyResources(this.homeButton, "homeButton");
            this.homeButton.Name = "homeButton";
            this.homeButton.UseVisualStyleBackColor = true;
            this.homeButton.Click += new System.EventHandler(this.homeButton_Click);
            // 
            // tabPanel
            // 
            resources.ApplyResources(this.tabPanel, "tabPanel");
            this.tabPanel.Controls.Add(this.languageLabel);
            this.tabPanel.Controls.Add(this.languageComboBox);
            this.tabPanel.Controls.Add(this.homeButton);
            this.tabPanel.Controls.Add(this.spritesButton);
            this.tabPanel.Controls.Add(this.assetButton);
            this.tabPanel.Controls.Add(this.audioButton);
            this.tabPanel.Controls.Add(this.converterButton);
            this.tabPanel.Controls.Add(this.docButton);
            this.tabPanel.Name = "tabPanel";
            // 
            // languageLabel
            // 
            resources.ApplyResources(this.languageLabel, "languageLabel");
            this.languageLabel.Name = "languageLabel";
            // 
            // languageComboBox
            // 
            this.languageComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.languageComboBox.FormattingEnabled = true;
            this.languageComboBox.Items.AddRange(new object[] {
            resources.GetString("languageComboBox.Items"),
            resources.GetString("languageComboBox.Items1"),
            resources.GetString("languageComboBox.Items2")});
            resources.ApplyResources(this.languageComboBox, "languageComboBox");
            this.languageComboBox.Name = "languageComboBox";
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
            resources.ApplyResources(this.mainPanel, "mainPanel");
            this.mainPanel.Name = "mainPanel";
            // 
            // homeUserControl
            // 
            this.homeUserControl.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.homeUserControl, "homeUserControl");
            this.homeUserControl.Name = "homeUserControl";
            // 
            // spriteCanvasUserControl
            // 
            resources.ApplyResources(this.spriteCanvasUserControl, "spriteCanvasUserControl");
            this.spriteCanvasUserControl.Name = "spriteCanvasUserControl";
            // 
            // spriteConverter1
            // 
            resources.ApplyResources(this.spriteConverter1, "spriteConverter1");
            this.spriteConverter1.Name = "spriteConverter1";
            // 
            // audioEditor1
            // 
            resources.ApplyResources(this.audioEditor1, "audioEditor1");
            this.audioEditor1.Name = "audioEditor1";
            // 
            // assetLibUserControl
            // 
            resources.ApplyResources(this.assetLibUserControl, "assetLibUserControl");
            this.assetLibUserControl.Name = "assetLibUserControl";
            // 
            // object_a772e2e2_83eb_4d99_b6b4_711e062d4da1
            // 
            this.object_a772e2e2_83eb_4d99_b6b4_711e062d4da1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.object_a772e2e2_83eb_4d99_b6b4_711e062d4da1, "object_a772e2e2_83eb_4d99_b6b4_711e062d4da1");
            this.object_a772e2e2_83eb_4d99_b6b4_711e062d4da1.Name = "object_a772e2e2_83eb_4d99_b6b4_711e062d4da1";
            // 
            // object_0c5900d7_5e34_45b9_ae16_66a4779e504e
            // 
            this.object_0c5900d7_5e34_45b9_ae16_66a4779e504e.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            resources.ApplyResources(this.object_0c5900d7_5e34_45b9_ae16_66a4779e504e, "object_0c5900d7_5e34_45b9_ae16_66a4779e504e");
            this.object_0c5900d7_5e34_45b9_ae16_66a4779e504e.Name = "object_0c5900d7_5e34_45b9_ae16_66a4779e504e";
            // 
            // VarCoreStudio
            // 
            resources.ApplyResources(this, "$this");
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

