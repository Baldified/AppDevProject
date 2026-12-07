using System.Drawing;
using System.Windows.Forms;

namespace VarCoreStudio
{
    partial class ColorPaletteForm
    {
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
            this.colorPalette1 = new ColorPalette();
            this.actions.SuspendLayout();
            this.SuspendLayout();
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
            this.cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            resources.ApplyResources(this.cancelButton, "cancelButton");
            this.cancelButton.Name = "cancelButton";
            // 
            // selectButton
            // 
            this.selectButton.DialogResult = System.Windows.Forms.DialogResult.OK;
            resources.ApplyResources(this.selectButton, "selectButton");
            this.selectButton.Name = "selectButton";
            // 
            // colorPalette1
            // 
            resources.ApplyResources(this.colorPalette1, "colorPalette1");
            this.colorPalette1.Name = "colorPalette1";
            // 
            // ColorPaletteForm
            // 
            this.AcceptButton = this.selectButton;
            this.CancelButton = this.cancelButton;
            resources.ApplyResources(this, "$this");
            this.Controls.Add(this.colorPalette1);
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

        private ColorPalette colorPalette1;
    }
}
