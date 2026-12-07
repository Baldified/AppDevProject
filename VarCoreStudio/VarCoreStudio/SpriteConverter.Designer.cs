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
            this.folderRow = new FlowLayoutPanel();
            this.sizeRow = new FlowLayoutPanel();
            this.pageRow = new FlowLayoutPanel();
            this.openButton = new Button();
            this.folderLabel = new Label();
            this.widthLabel = new Label();
            this.heightLabel = new Label();
            this.maxWidth = new NumericUpDown();
            this.maxHeight = new NumericUpDown();
            this.convertButton = new Button();
            this.saveButton = new Button();
            this.pageList = new ComboBox();
            this.previewPictureBox = new PictureBox();
            this.SuspendLayout();
            this.folderRow.Dock = DockStyle.Top;
            this.folderRow.AutoSize = true;
            this.sizeRow.Dock = DockStyle.Top;
            this.sizeRow.AutoSize = true;
            this.pageRow.Dock = DockStyle.Top;
            this.pageRow.AutoSize = true;
            this.openButton.Text = "Open PNG folder";
            this.openButton.AutoSize = true;
            this.folderLabel.Text = "No folder selected";
            this.folderLabel.AutoSize = true;
            this.widthLabel.Text = "Max width (px)";
            this.widthLabel.AutoSize = true;
            this.heightLabel.Text = "Max height (px)";
            this.heightLabel.AutoSize = true;
            this.convertButton.Text = "Convert";
            this.convertButton.AutoSize = true;
            this.saveButton.Text = "Save all sheets";
            this.saveButton.AutoSize = true;
            this.maxWidth.Minimum = 1m;
            this.maxWidth.Maximum = 8192m;
            this.maxWidth.Value = 1024m;
            this.maxWidth.Width = 70;
            this.maxWidth.ValueChanged += new System.EventHandler(this.ResolutionChanged);
            this.maxHeight.Minimum = 1m;
            this.maxHeight.Maximum = 8192m;
            this.maxHeight.Value = 1024m;
            this.maxHeight.Width = 70;
            this.maxHeight.ValueChanged += new System.EventHandler(this.ResolutionChanged);
            this.convertButton.Enabled = false;
            this.saveButton.Enabled = false;
            this.pageList.DropDownStyle = ComboBoxStyle.DropDownList;
            this.pageList.Width = 235;
            this.previewPictureBox.Dock = DockStyle.Fill;
            this.previewPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            this.previewPictureBox.BackColor = Color.DimGray;
            this.openButton.Click += new System.EventHandler(this.OpenFolder);
            this.convertButton.Click += new System.EventHandler(this.ConvertFolder);
            this.saveButton.Click += new System.EventHandler(this.SaveSheets);
            this.pageList.SelectedIndexChanged += new System.EventHandler(this.ShowPage);
            this.folderRow.Controls.Add(this.openButton);
            this.folderRow.Controls.Add(this.folderLabel);
            this.sizeRow.Controls.Add(this.widthLabel);
            this.sizeRow.Controls.Add(this.maxWidth);
            this.sizeRow.Controls.Add(this.heightLabel);
            this.sizeRow.Controls.Add(this.maxHeight);
            this.sizeRow.Controls.Add(this.convertButton);
            this.pageRow.Controls.Add(this.pageList);
            this.pageRow.Controls.Add(this.saveButton);
            this.Controls.Add(this.previewPictureBox);
            this.Controls.Add(this.pageRow);
            this.Controls.Add(this.sizeRow);
            this.Controls.Add(this.folderRow);
            this.Padding = new Padding(10);
            this.Size = new Size(625, 480);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
