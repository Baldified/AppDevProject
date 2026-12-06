using System.Drawing;
using System.Windows.Forms;

namespace VarCoreStudio
{
    partial class ColorPaletteForm
    {
        private ColorPalette palette;
        private Panel preview;
        private FlowLayoutPanel actions;
        private Button selectButton;
        private Button cancelButton;

        private void InitializeComponent()
        {
            this.palette = new ColorPalette();
            this.preview = new Panel();
            this.actions = new FlowLayoutPanel();
            this.selectButton = new Button();
            this.cancelButton = new Button();
            this.SuspendLayout();
            this.palette.Dock = DockStyle.Fill;
            this.preview.AccessibleName = "Selected color";
            this.preview.BackColor = Color.Black;
            this.preview.BorderStyle = BorderStyle.FixedSingle;
            this.preview.Size = new Size(40, 23);
            this.selectButton.Text = "Select";
            this.selectButton.DialogResult = DialogResult.OK;
            this.cancelButton.Text = "Cancel";
            this.cancelButton.DialogResult = DialogResult.Cancel;
            this.actions.AutoSize = true;
            this.actions.Dock = DockStyle.Bottom;
            this.actions.FlowDirection = FlowDirection.RightToLeft;
            this.actions.Controls.Add(this.cancelButton);
            this.actions.Controls.Add(this.selectButton);
            this.actions.Controls.Add(this.preview);
            this.Controls.Add(this.palette);
            this.Controls.Add(this.actions);
            this.AcceptButton = this.selectButton;
            this.CancelButton = this.cancelButton;
            this.ClientSize = new Size(400, 280);
            this.Padding = new Padding(8);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Color Palette";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
