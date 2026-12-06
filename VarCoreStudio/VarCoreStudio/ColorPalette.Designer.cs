namespace VarCoreStudio
{
    partial class ColorPalette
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
            this.tlpColorGrid = new System.Windows.Forms.TableLayoutPanel();
            this.SuspendLayout();
            // 
            // tlpColorGrid
            // 
            this.tlpColorGrid.ColumnCount = 2;
            this.tlpColorGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpColorGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpColorGrid.Location = new System.Drawing.Point(4, 4);
            this.tlpColorGrid.Name = "tlpColorGrid";
            this.tlpColorGrid.RowCount = 2;
            this.tlpColorGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpColorGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpColorGrid.Size = new System.Drawing.Size(313, 190);
            this.tlpColorGrid.TabIndex = 0;
            // 
            // ColorPalette
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tlpColorGrid);
            this.Name = "ColorPalette";
            this.Size = new System.Drawing.Size(320, 197);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpColorGrid;
    }
}
