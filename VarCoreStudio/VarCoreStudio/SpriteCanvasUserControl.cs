using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VarCoreStudio
{
    public partial class SpriteCanvasUserControl : UserControl
    {
        ImageFormat format = ImageFormat.Png; //DEFAULT
        Bitmap drawing;
        string fileName;
        bool ShouldPaint { get; set; } = false;
        public SpriteCanvasUserControl()
        {
            InitializeComponent();
            formatComboBox.SelectedIndex = 0;
        }

        private void spriteCanvasPictureBox_MouseDown(object sender, MouseEventArgs e)
        {
            ShouldPaint = true;
        }

        private void spriteCanvasPictureBox_MouseUp(object sender, MouseEventArgs e)
        {
            ShouldPaint = false;
        }

        private void spriteCanvasPictureBox_MouseMove(object sender, MouseEventArgs e)
        {
            if (ShouldPaint)
            {
                using (Graphics g = spriteCanvasPictureBox.CreateGraphics())
                {
                    g.FillRectangle(Brushes.Black, e.X, e.Y, 5, 5);
                }
            }
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            drawing = new Bitmap(spriteCanvasPictureBox.Width, spriteCanvasPictureBox.Height);
            spriteCanvasPictureBox.Image = drawing;

            if (spriteCanvasPictureBox.Image == null)
            {
                MessageBox.Show("There is no image to save.");
                return;
            }
            if(fileNameTextBox == null)
            {
                MessageBox.Show("Give the sprite a name.");
                return;
            }
            SaveFileDialog saveFile = new SaveFileDialog();

            if (saveFile.ShowDialog() == DialogResult.OK)
            {
                spriteCanvasPictureBox.Image.Save($"../../Sprites/{fileName}.{format.ToString().ToLower()}", format);
                MessageBox.Show("The sprite has been saved in Sprites folder.");
            }
        }

        private void formatComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (formatComboBox.SelectedIndex)
            {
                case 0: format = ImageFormat.Png; break;
                case 1: format = ImageFormat.Jpeg; break;
            }
        }

        private void fileNameTextBox_TextChanged(object sender, EventArgs e)
        {
            fileName = fileNameTextBox.Text;
        }
    }
}
