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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ColorPaletteForm));
            this.preview = new System.Windows.Forms.Panel();
            this.actions = new System.Windows.Forms.FlowLayoutPanel();
            this.cancelButton = new System.Windows.Forms.Button();
            this.selectButton = new System.Windows.Forms.Button();
            this.actions.SuspendLayout();
            this.SuspendLayout();
            // 
            // palette
            // 
            resources.ApplyResources(this.palette, "palette");
            this.palette.Name = "palette";
            // 
            // preview
            // 
            resources.ApplyResources(this.preview, "preview");
            this.preview.BackColor = System.Drawing.Color.Black;
            this.preview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.preview.Name = "preview";
            // 
            // actions
            // 
            resources.ApplyResources(this.actions, "actions");
            this.actions.Controls.Add(this.cancelButton);
            this.actions.Controls.Add(this.selectButton);
            this.actions.Controls.Add(this.preview);
            this.actions.Name = "actions";
            // 
            // cancelButton
            // 
            resources.ApplyResources(this.cancelButton, "cancelButton");
            this.cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.cancelButton.Name = "cancelButton";
            // 
            // selectButton
            // 
            resources.ApplyResources(this.selectButton, "selectButton");
            this.selectButton.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.selectButton.Name = "selectButton";
            // 
            // ColorPaletteForm
            // 
            this.AcceptButton = this.selectButton;
            resources.ApplyResources(this, "$this");
            this.CancelButton = this.cancelButton;
            this.Controls.Add(this.palette);
            this.Controls.Add(this.actions);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ColorPaletteForm";
            this.ShowInTaskbar = false;
            this.actions.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}
