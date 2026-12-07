namespace VarCoreStudio
{
    partial class DocumentationUserControl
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DocumentationUserControl));
            this.docRichTextBox = new System.Windows.Forms.RichTextBox();
            this.userManualLinkLabel = new System.Windows.Forms.LinkLabel();
            this.SuspendLayout();
            // 
            // docRichTextBox
            // 
            this.docRichTextBox.Dock = System.Windows.Forms.DockStyle.Top;
            this.docRichTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.docRichTextBox.Location = new System.Drawing.Point(50, 25);
            this.docRichTextBox.Name = "docRichTextBox";
            this.docRichTextBox.Size = new System.Drawing.Size(508, 247);
            this.docRichTextBox.TabIndex = 1;
            this.docRichTextBox.Text = resources.GetString("docRichTextBox.Text");
            // 
            // userManualLinkLabel
            // 
            this.userManualLinkLabel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.userManualLinkLabel.Location = new System.Drawing.Point(50, 383);
            this.userManualLinkLabel.Name = "userManualLinkLabel";
            this.userManualLinkLabel.Size = new System.Drawing.Size(508, 35);
            this.userManualLinkLabel.TabIndex = 2;
            this.userManualLinkLabel.TabStop = true;
            this.userManualLinkLabel.Text = "Click here for more info";
            this.userManualLinkLabel.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // DocumentationUserControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.userManualLinkLabel);
            this.Controls.Add(this.docRichTextBox);
            this.Name = "DocumentationUserControl";
            this.Padding = new System.Windows.Forms.Padding(50, 25, 50, 25);
            this.Size = new System.Drawing.Size(608, 443);
            this.SizeChanged += new System.EventHandler(this.DocumentationUserControl_SizeChanged);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.RichTextBox docRichTextBox;
        private System.Windows.Forms.LinkLabel userManualLinkLabel;
    }
}
