namespace VarCoreStudio
{
    partial class DocUserControl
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DocUserControl));
            this.docRichTextBox = new System.Windows.Forms.RichTextBox();
            this.SuspendLayout();
            // 
            // docRichTextBox
            // 
            this.docRichTextBox.Dock = System.Windows.Forms.DockStyle.Top;
            this.docRichTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.docRichTextBox.Location = new System.Drawing.Point(50, 25);
            this.docRichTextBox.Name = "docRichTextBox";
            this.docRichTextBox.Size = new System.Drawing.Size(585, 332);
            this.docRichTextBox.TabIndex = 0;
            this.docRichTextBox.Text = resources.GetString("docRichTextBox.Text");
            // 
            // DocUserControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.docRichTextBox);
            this.Name = "DocUserControl";
            this.Padding = new System.Windows.Forms.Padding(50, 25, 50, 50);
            this.Size = new System.Drawing.Size(685, 546);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.RichTextBox docRichTextBox;
    }
}
