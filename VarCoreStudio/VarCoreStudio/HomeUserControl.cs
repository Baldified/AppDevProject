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
        Timer dateTimer = new Timer();
        public HomeUserControl()
        {
            InitializeComponent();
            dateTimer.Interval = 1000;
            dateTimer.Tick += timer_Tick;
            dateTimer.Start();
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

            // Date Label and Title Label Auto Resize
            int labelW = Math.Max(100, w / 10);
            int labelH = Math.Max(25, h / 30);

            dateLabel.Font = new Font("Microsoft Sans Serif", Math.Max(8, labelH / 2.5f), FontStyle.Regular);
            titleLabel.Font = new Font("Microsoft Sans Serif", Math.Max(14, labelH / 1.5f), FontStyle.Regular);
            welcomeLabel.Font = new Font("Microsoft Sans Serif", Math.Max(8, labelH / 2.5f), FontStyle.Regular);
        }

        private void timer_Tick(object sender, EventArgs e)
        {
            dateLabel.Text = DateTime.Now.ToString("MMM dd, yyyy --- hh:mm:ss tt");
        }
    }
}
