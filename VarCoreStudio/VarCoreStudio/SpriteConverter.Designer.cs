using System.Drawing;
using System.Windows.Forms;

namespace VarCoreStudio
{
    partial class SpriteConverter
    {
        private FlowLayoutPanel folderRow;
        private FlowLayoutPanel sizeRow;
        private FlowLayoutPanel pageRow;
        private Button openButton;
        private Label folderLabel;
        private Label widthLabel;
        private Label heightLabel;
        private NumericUpDown maxWidth;
        private NumericUpDown maxHeight;
        private Button convertButton;
        private Button saveButton;
        private ComboBox pageList;
        private PictureBox previewPictureBox;

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SpriteConverter));
            this.folderRow = new System.Windows.Forms.FlowLayoutPanel();
            this.openButton = new System.Windows.Forms.Button();
            this.folderLabel = new System.Windows.Forms.Label();
            this.sizeRow = new System.Windows.Forms.FlowLayoutPanel();
            this.widthLabel = new System.Windows.Forms.Label();
            this.maxWidth = new System.Windows.Forms.NumericUpDown();
            this.heightLabel = new System.Windows.Forms.Label();
            this.maxHeight = new System.Windows.Forms.NumericUpDown();
            this.convertButton = new System.Windows.Forms.Button();
            this.pageRow = new System.Windows.Forms.FlowLayoutPanel();
            this.pageList = new System.Windows.Forms.ComboBox();
            this.saveButton = new System.Windows.Forms.Button();
            this.previewPictureBox = new System.Windows.Forms.PictureBox();
            this.folderRow.SuspendLayout();
            this.sizeRow.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.maxWidth)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.maxHeight)).BeginInit();
            this.pageRow.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.previewPictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // folderRow
            // 
            resources.ApplyResources(this.folderRow, "folderRow");
            this.folderRow.Controls.Add(this.openButton);
            this.folderRow.Controls.Add(this.folderLabel);
            this.folderRow.Name = "folderRow";
            // 
            // openButton
            // 
            resources.ApplyResources(this.openButton, "openButton");
            this.openButton.Name = "openButton";
            this.openButton.Click += new System.EventHandler(this.OpenFolder);
            // 
            // folderLabel
            // 
            resources.ApplyResources(this.folderLabel, "folderLabel");
            this.folderLabel.Name = "folderLabel";
            // 
            // sizeRow
            // 
            resources.ApplyResources(this.sizeRow, "sizeRow");
            this.sizeRow.Controls.Add(this.widthLabel);
            this.sizeRow.Controls.Add(this.maxWidth);
            this.sizeRow.Controls.Add(this.heightLabel);
            this.sizeRow.Controls.Add(this.maxHeight);
            this.sizeRow.Controls.Add(this.convertButton);
            this.sizeRow.Name = "sizeRow";
            // 
            // widthLabel
            // 
            resources.ApplyResources(this.widthLabel, "widthLabel");
            this.widthLabel.Name = "widthLabel";
            // 
            // maxWidth
            // 
            resources.ApplyResources(this.maxWidth, "maxWidth");
            this.maxWidth.Maximum = new decimal(new int[] {
            8192,
            0,
            0,
            0});
            this.maxWidth.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.maxWidth.Name = "maxWidth";
            this.maxWidth.Value = new decimal(new int[] {
            1024,
            0,
            0,
            0});
            this.maxWidth.ValueChanged += new System.EventHandler(this.ResolutionChanged);
            // 
            // heightLabel
            // 
            resources.ApplyResources(this.heightLabel, "heightLabel");
            this.heightLabel.Name = "heightLabel";
            // 
            // maxHeight
            // 
            resources.ApplyResources(this.maxHeight, "maxHeight");
            this.maxHeight.Maximum = new decimal(new int[] {
            8192,
            0,
            0,
            0});
            this.maxHeight.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.maxHeight.Name = "maxHeight";
            this.maxHeight.Value = new decimal(new int[] {
            1024,
            0,
            0,
            0});
            this.maxHeight.ValueChanged += new System.EventHandler(this.ResolutionChanged);
            // 
            // convertButton
            // 
            resources.ApplyResources(this.convertButton, "convertButton");
            this.convertButton.Name = "convertButton";
            this.convertButton.Click += new System.EventHandler(this.ConvertFolder);
            // 
            // pageRow
            // 
            resources.ApplyResources(this.pageRow, "pageRow");
            this.pageRow.Controls.Add(this.pageList);
            this.pageRow.Controls.Add(this.saveButton);
            this.pageRow.Name = "pageRow";
            // 
            // pageList
            // 
            resources.ApplyResources(this.pageList, "pageList");
            this.pageList.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.pageList.Name = "pageList";
            this.pageList.SelectedIndexChanged += new System.EventHandler(this.ShowPage);
            // 
            // saveButton
            // 
            resources.ApplyResources(this.saveButton, "saveButton");
            this.saveButton.Name = "saveButton";
            this.saveButton.Click += new System.EventHandler(this.SaveSheets);
            // 
            // previewPictureBox
            // 
            resources.ApplyResources(this.previewPictureBox, "previewPictureBox");
            this.previewPictureBox.BackColor = System.Drawing.Color.DimGray;
            this.previewPictureBox.Name = "previewPictureBox";
            this.previewPictureBox.TabStop = false;
            // 
            // SpriteConverter
            // 
            resources.ApplyResources(this, "$this");
            this.Controls.Add(this.previewPictureBox);
            this.Controls.Add(this.pageRow);
            this.Controls.Add(this.sizeRow);
            this.Controls.Add(this.folderRow);
            this.Name = "SpriteConverter";
            this.folderRow.ResumeLayout(false);
            this.folderRow.PerformLayout();
            this.sizeRow.ResumeLayout(false);
            this.sizeRow.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.maxWidth)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.maxHeight)).EndInit();
            this.pageRow.ResumeLayout(false);
            this.pageRow.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.previewPictureBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}
