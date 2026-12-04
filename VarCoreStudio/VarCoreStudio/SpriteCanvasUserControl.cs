using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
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
            drawing = new Bitmap(spriteCanvasPictureBox.Width, spriteCanvasPictureBox.Height);
            spriteCanvasPictureBox.Image = drawing;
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
                using (Graphics g = Graphics.FromImage(drawing))
                {
                    g.FillRectangle(Brushes.Red, e.X, e.Y, 5, 5);
                }

                spriteCanvasPictureBox.Invalidate();
            }
        }

        private void saveButton_Click(object sender, EventArgs e)
        {

            if (spriteCanvasPictureBox.Image == null)
            {
                MessageBox.Show("There is no image to save.");
                return;
            }

            if(string.IsNullOrWhiteSpace(fileNameTextBox.Text))
            {
                MessageBox.Show("Give the file a name.");
                return;
            }

            SaveFileDialog saveFile = new SaveFileDialog();

            saveFile.Title = "Save Sprite";
            saveFile.FileName = fileName + $".{format.ToString().ToLower()}";

            if (saveFile.ShowDialog() == DialogResult.OK)
            {
                drawing.Save(saveFile.FileName, format);

                MessageBox.Show("Sprite saved successfully!");
            }
        }

        private void formatComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (formatComboBox.SelectedIndex)
            {
                case 0: format = ImageFormat.Png; break;
                case 1: format = ImageFormat.Jpeg; break;
                case 2: format = ImageFormat.Bmp; break;
            }
        }

        private void fileNameTextBox_TextChanged(object sender, EventArgs e)
        {
            fileName = fileNameTextBox.Text;
        }

        private void clearButton_Click(object sender, EventArgs e)
        {
            using (Graphics g = Graphics.FromImage(drawing))
            {
                g.Clear(Color.Transparent);
            }

            spriteCanvasPictureBox.Invalidate();
        }
    }
}
