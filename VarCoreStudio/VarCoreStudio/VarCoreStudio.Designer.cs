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
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.spriteCanvasUserControl = new SpriteCanvasUserControl();
            this.tabPage.SuspendLayout();
            this.spriteCanvasTabPage.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabPage
            // 
            this.tabPage.Controls.Add(this.spriteCanvasTabPage);
            this.tabPage.Controls.Add(this.tabPage2);
            this.tabPage.Location = new System.Drawing.Point(0, -1);
            this.tabPage.Name = "tabPage";
            this.tabPage.SelectedIndex = 0;
            this.tabPage.Size = new System.Drawing.Size(739, 506);
            this.tabPage.TabIndex = 1;
            // 
            // spriteCanvasTabPage
            // 
            this.spriteCanvasTabPage.Controls.Add(this.spriteCanvasUserControl);
            this.spriteCanvasTabPage.Location = new System.Drawing.Point(4, 22);
            this.spriteCanvasTabPage.Name = "spriteCanvasTabPage";
            this.spriteCanvasTabPage.Padding = new System.Windows.Forms.Padding(3);
            this.spriteCanvasTabPage.Size = new System.Drawing.Size(731, 480);
            this.spriteCanvasTabPage.TabIndex = 0;
            this.spriteCanvasTabPage.Text = "Sprite Canvas";
            this.spriteCanvasTabPage.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(731, 480);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "tabPage2";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // spriteCanvasUserControl1
            // 
            this.spriteCanvasUserControl.Location = new System.Drawing.Point(0, 0);
            this.spriteCanvasUserControl.Name = "spriteCanvasUserControl1";
            this.spriteCanvasUserControl.Size = new System.Drawing.Size(731, 480);
            this.spriteCanvasUserControl.TabIndex = 0;
            // 
            // VarCoreStudio
            // 
            this.ClientSize = new System.Drawing.Size(736, 505);
            this.Controls.Add(this.tabPage);
            this.Name = "VarCoreStudio";
            this.tabPage.ResumeLayout(false);
            this.spriteCanvasTabPage.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.TabControl tabPage;
        private System.Windows.Forms.TabPage spriteCanvasTabPage;
        private SpriteCanvasUserControl spriteCanvasUserControl;
        private System.Windows.Forms.TabPage tabPage2;
    }
}

