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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace VarCoreStudio
{   
    public partial class AssetLibUserControl : UserControl
    {
        OpenFileDialog file;
        public AssetLibUserControl()
        {
            InitializeComponent();

            largeImageList.ImageSize = new Size(200, 200);
            largeImageList.ColorDepth = ColorDepth.Depth32Bit;

            listView.View = View.LargeIcon;
            listView.LargeImageList = largeImageList;

            this.SizeChanged += AssetLibUserControl_SizeChanged;
            ResizeControls();
        }

        private void importButton_Click(object sender, EventArgs e)
        {
            using (file = new OpenFileDialog())
            {
                file.Multiselect = true;
                file.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

                if (file.ShowDialog() == DialogResult.OK)
                {
                    foreach (string file in file.FileNames)
                    {
                        using (Image original = Image.FromFile(file))
                        {
                            Bitmap thumbnail = new Bitmap(original, largeImageList.ImageSize = new Size(256, 256));
                            largeImageList.Images.Add(thumbnail);
                        }

                        int imageIndex = largeImageList.Images.Count - 1;
                        ListViewItem item = new ListViewItem
                        {
                            Text = Path.GetFileName(file), ImageIndex = imageIndex
                        };
                        listView.Items.Clear();
                        listView.Items.Add(item);
                    }
                }
            }
        }
        private void AssetLibUserControl_SizeChanged(object sender, EventArgs e)
        {
            ResizeControls();
        }

        private void ResizeControls()
        {
            int w = this.ClientSize.Width;
            int h = this.ClientSize.Height;

            // Import Button Auto Resize
            int buttonW = Math.Max(75, w / 8);
            int buttonH = Math.Max(25, h / 20);

            importButton.Size = new Size(buttonW, buttonH);

            importButton.Location = new Point(5, Math.Max(0, h - buttonH - 5));

            // ListView Auto Resize
            int listW = Math.Max(100, w - 10);
            int listH = Math.Max(100, h - buttonH - 15);

            listView.Size = new Size(listW, listH);

            listView.Location = new Point(Math.Max(0, (w - listW) / 2), 5);
        }
    }
}
