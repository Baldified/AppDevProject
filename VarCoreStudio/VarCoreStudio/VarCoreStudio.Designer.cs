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
            this.tabPage = new System.Windows.Forms.TabControl();
            this.spriteCanvasTabPage = new System.Windows.Forms.TabPage();
            this.spriteCanvasUserControl = new SpriteCanvasUserControl();
            this.assetLibTabPage = new System.Windows.Forms.TabPage();
            this.assetLibUserControl = new AssetLibUserControl();
            this.tabPage.SuspendLayout();
            this.spriteCanvasTabPage.SuspendLayout();
            this.assetLibTabPage.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabPage
            // 
            this.tabPage.Alignment = System.Windows.Forms.TabAlignment.Left;
            this.tabPage.Controls.Add(this.spriteCanvasTabPage);
            this.tabPage.Controls.Add(this.assetLibTabPage);
            this.tabPage.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabPage.Location = new System.Drawing.Point(0, -1);
            this.tabPage.Multiline = true;
            this.tabPage.Name = "tabPage";
            this.tabPage.SelectedIndex = 0;
            this.tabPage.Size = new System.Drawing.Size(735, 505);
            this.tabPage.TabIndex = 1;
            // 
            // spriteCanvasTabPage
            // 
            this.spriteCanvasTabPage.AllowDrop = true;
            this.spriteCanvasTabPage.AutoScroll = true;
            this.spriteCanvasTabPage.Controls.Add(this.spriteCanvasUserControl);
            this.spriteCanvasTabPage.Location = new System.Drawing.Point(23, 4);
            this.spriteCanvasTabPage.Name = "spriteCanvasTabPage";
            this.spriteCanvasTabPage.Padding = new System.Windows.Forms.Padding(3);
            this.spriteCanvasTabPage.Size = new System.Drawing.Size(708, 497);
            this.spriteCanvasTabPage.TabIndex = 0;
            this.spriteCanvasTabPage.Text = "Sprite Canvas";
            this.spriteCanvasTabPage.UseVisualStyleBackColor = true;
            // 
            // spriteCanvasUserControl
            // 
            this.spriteCanvasUserControl.Location = new System.Drawing.Point(0, 0);
            this.spriteCanvasUserControl.Name = "spriteCanvasUserControl";
            this.spriteCanvasUserControl.Size = new System.Drawing.Size(689, 654);
            this.spriteCanvasUserControl.TabIndex = 0;
            // 
            // assetLibTabPage
            // 
            this.assetLibTabPage.AutoScroll = true;
            this.assetLibTabPage.Controls.Add(this.assetLibUserControl);
            this.assetLibTabPage.Location = new System.Drawing.Point(23, 4);
            this.assetLibTabPage.Name = "assetLibTabPage";
            this.assetLibTabPage.Padding = new System.Windows.Forms.Padding(3);
            this.assetLibTabPage.Size = new System.Drawing.Size(708, 497);
            this.assetLibTabPage.TabIndex = 1;
            this.assetLibTabPage.Text = "Asset Lib";
            this.assetLibTabPage.UseVisualStyleBackColor = true;
            // 
            // assetLibUserControl1
            // 
            this.assetLibUserControl.Location = new System.Drawing.Point(0, 0);
            this.assetLibUserControl.Name = "assetLibUserControl1";
            this.assetLibUserControl.Size = new System.Drawing.Size(705, 599);
            this.assetLibUserControl.TabIndex = 0;
            // 
            // VarCoreStudio
            // 
            this.ClientSize = new System.Drawing.Size(736, 505);
            this.Controls.Add(this.tabPage);
            this.Name = "VarCoreStudio";
            this.tabPage.ResumeLayout(false);
            this.spriteCanvasTabPage.ResumeLayout(false);
            this.assetLibTabPage.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.TabControl tabPage;
        private System.Windows.Forms.TabPage spriteCanvasTabPage;
        private System.Windows.Forms.TabPage assetLibTabPage;
        private SpriteCanvasUserControl spriteCanvasUserControl;
        private AssetLibUserControl assetLibUserControl;
    }
}

