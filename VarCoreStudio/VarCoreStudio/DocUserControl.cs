using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VarCoreStudio
{
    public partial class DocUserControl : UserControl
    {
        public DocUserControl()
        {
            InitializeComponent();
            this.SizeChanged += DocumentationUserControl_SizeChanged;
            ResizeControls();
        }

        private void DocumentationUserControl_SizeChanged(object sender, EventArgs e)
        {
            ResizeControls();
        }

        private void ResizeControls()
        {
            int w = this.ClientSize.Width;
            int h = this.ClientSize.Height;
            int marginW = w / 100;
            int marginH = h / 100;

            this.Padding = new Padding(marginW * 10, marginH * 2, marginW * 10, marginH * 10);
            docRichTextBox.Size = new Size(w, marginH * 60);
            docRichTextBox.Location = new Point(0, 0);
        }

        private void userManualLink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string userManual = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "USERMANUAL.pdf");

            if (File.Exists(userManual))
            {
                userManualLink.LinkVisited = true;

                System.Diagnostics.Process.Start(
                    new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = userManual,
                        UseShellExecute = true
                    }
                );
            }
            else
            {
                MessageBox.Show("USERMANUAL.pdf not found!");
            }
        }
    }
}