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
    }
}
