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
            this.spriteCanvasUserControl = new SpriteCanvasUserControl();
            this.SuspendLayout();
            // 
            // spriteCanvasUserControl1
            // 
            this.spriteCanvasUserControl.Location = new System.Drawing.Point(0, 0);
            this.spriteCanvasUserControl.Name = "spriteCanvasUserControl1";
            this.spriteCanvasUserControl.Size = new System.Drawing.Size(624, 415);
            this.spriteCanvasUserControl.TabIndex = 0;
            // 
            // VarCoreStudio
            // 
            this.ClientSize = new System.Drawing.Size(652, 454);
            this.Controls.Add(this.spriteCanvasUserControl);
            this.Name = "VarCoreStudio";
            this.ResumeLayout(false);

        }

        private SpriteCanvasUserControl spriteCanvasUserControl;
    }
}

