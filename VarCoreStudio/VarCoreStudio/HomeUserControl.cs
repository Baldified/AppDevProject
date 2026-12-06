using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VarCoreStudio
{
    public partial class HomeUserControl : UserControl
    {
        public HomeUserControl()
        {
            InitializeComponent();
            dateLabel.Text = DateTime.Now.ToString("MMM dd, yyyy");
            ResizeControls();
        }

        private void HomeUserControl_SizeChanged(object sender, EventArgs e)
        {
            ResizeControls();
        }

        private void ResizeControls()
        {
            int w = this.ClientSize.Width;
            int h = this.ClientSize.Height;

            // Date Label Auto Resize
            int labelW = Math.Max(100, w / 10);
            int labelH = Math.Max(25, h / 30);

            dateLabel.Size = new Size(labelW, labelH);

            // Keep label inside the UserControl
            dateLabel.Location = new Point(
                Math.Max(0, w - dateLabel.Width - 10),
                10
            );

            dateLabel.Font = new Font("Microsoft Sans Serif", Math.Max(8, labelH / 2.5f), FontStyle.Regular);
        }
    }
}
