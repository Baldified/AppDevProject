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
            ((System.ComponentModel.ISupportInitialize)(this.spriteCanvasPictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // spriteCanvasPictureBox
            // 
            this.spriteCanvasPictureBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.spriteCanvasPictureBox.Location = new System.Drawing.Point(3, 3);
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
            this.saveButton.Location = new System.Drawing.Point(102, 349);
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
            this.fileNameLabel.Location = new System.Drawing.Point(181, 359);
            this.fileNameLabel.Name = "fileNameLabel";
            this.fileNameLabel.Size = new System.Drawing.Size(74, 18);
            this.fileNameLabel.TabIndex = 0;
            this.fileNameLabel.Text = "File Name :";
            // 
            // fileNameTextBox
            // 
            this.fileNameTextBox.Location = new System.Drawing.Point(261, 358);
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
            this.formatComboBox.Location = new System.Drawing.Point(483, 358);
            this.formatComboBox.Name = "formatComboBox";
            this.formatComboBox.Size = new System.Drawing.Size(121, 21);
            this.formatComboBox.TabIndex = 4;
            this.formatComboBox.SelectedIndexChanged += new System.EventHandler(this.formatComboBox_SelectedIndexChanged);
            // 
            // formatLabel
            // 
            this.formatLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.formatLabel.Location = new System.Drawing.Point(422, 359);
            this.formatLabel.Name = "formatLabel";
            this.formatLabel.Size = new System.Drawing.Size(55, 18);
            this.formatLabel.TabIndex = 5;
            this.formatLabel.Text = "Format :";
            // 
            // clearButton
            // 
            this.clearButton.Location = new System.Drawing.Point(27, 349);
            this.clearButton.Name = "clearButton";
            this.clearButton.Size = new System.Drawing.Size(58, 36);
            this.clearButton.TabIndex = 6;
            this.clearButton.Text = "Clear";
            this.clearButton.UseVisualStyleBackColor = true;
            this.clearButton.Click += new System.EventHandler(this.clearButton_Click);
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
            this.Name = "SpriteCanvasUserControl";
            this.Size = new System.Drawing.Size(624, 406);
            ((System.ComponentModel.ISupportInitialize)(this.spriteCanvasPictureBox)).EndInit();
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
    }
}
