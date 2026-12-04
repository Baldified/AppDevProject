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
        Brush color; //DEFAULT
        Bitmap drawing;
        Graphics g;
        string fileName;
        bool ShouldPaint { get; set; } = false;
        public SpriteCanvasUserControl()
        {
            InitializeComponent();
            drawing = new Bitmap(spriteCanvasPictureBox.Width, spriteCanvasPictureBox.Height);
            spriteCanvasPictureBox.Image = drawing;
            formatComboBox.SelectedIndex = 0;
            g = Graphics.FromImage(drawing);
            blackColorMenuItem.Checked = true;
            transparentBackgroundMenuItem.Checked = true;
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
                SelectColor();
                g.FillRectangle(color, e.X, e.Y, 5, 5);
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
            g.Clear(Color.Transparent);
            spriteCanvasPictureBox.Invalidate();
        }

        private void blackColorMenuItem_Click(object sender, EventArgs e)
        {
            ClearColor();
            blackColorMenuItem.Checked = true;
        }

        private void whiteColorMenuItem_Click(object sender, EventArgs e)
        {
            ClearColor();
            whiteColorMenuItem.Checked = true;
        }

        private void redColorMenuItem_Click(object sender, EventArgs e)
        {
            ClearColor();
            redColorMenuItem.Checked = true;
        }

        private void greenColorMenuItem_Click(object sender, EventArgs e)
        {
            ClearColor();
            greenColorMenuItem.Checked = true;
        }

        private void blueColorMenuItem_Click(object sender, EventArgs e)
        {
            ClearColor();
            blueColorMenuItem.Checked = true;
        }

        private void purpleColorMenuItem_Click(object sender, EventArgs e)
        {
            ClearColor();
            purpleColorMenuItem.Checked = true;
        }

        private void yellowColorMenuItem_Click(object sender, EventArgs e)
        {
            ClearColor();
            yellowColorMenuItem.Checked = true;
        }

        private void SelectColor()
        {
            if (blackColorMenuItem.Checked)
            {
                color = Brushes.Black;
            }
            if (whiteBackgroundMenuItem.Checked)
            {
                color = Brushes.White;
            }
            if (redColorMenuItem.Checked)
            {
                color = Brushes.Red;
            }
            if (greenColorMenuItem.Checked)
            {
                color = Brushes.Green;
            }
            if (blueColorMenuItem.Checked)
            {
                color = Brushes.Blue;
            }
            if (purpleColorMenuItem.Checked)
            {
                color = Brushes.Purple;
            }
            if (yellowColorMenuItem.Checked)
            {
                color = Brushes.Yellow;
            }
        }

        private void ClearColor()
        {
            blackColorMenuItem.Checked = false;
            whiteColorMenuItem.Checked = false;
            redColorMenuItem.Checked = false;
            greenColorMenuItem.Checked = false;
            blueColorMenuItem.Checked = false;
            purpleColorMenuItem.Checked = false;
            yellowColorMenuItem.Checked = false;
        }

        private void whiteBackgroundMenuItem_Click(object sender, EventArgs e)
        {
            if(BGWarning())
            {
                ClearBackground();
                whiteBackgroundMenuItem.Checked = true;
                SelectBackground();
            }
        }

        private void blackBackgroundMenuItem_Click(object sender, EventArgs e)
        {
            if (BGWarning())
            {
                ClearBackground();
                blackBackgroundMenuItem.Checked = true;
                SelectBackground();
            }
        }

        private void transparentBackgroundMenuItem_Click(object sender, EventArgs e)
        {
            if (BGWarning())
            {
                ClearBackground();
                transparentBackgroundMenuItem.Checked = true;
                SelectBackground();
            }
        }

        private void SelectBackground()
        {
            if (whiteBackgroundMenuItem.Checked)
            {
                g.Clear(Color.White);
                spriteCanvasPictureBox.Invalidate();
            }
            if (blackBackgroundMenuItem.Checked)
            {
                g.Clear(Color.Black);
                spriteCanvasPictureBox.Invalidate();

            }
            if (transparentBackgroundMenuItem.Checked)
            {
                g.Clear(Color.Transparent);
                spriteCanvasPictureBox.Invalidate();
            }
        }

        private void ClearBackground()
        {
            whiteBackgroundMenuItem.Checked = false;
            blackBackgroundMenuItem.Checked = false;
            transparentBackgroundMenuItem.Checked = false;
        }

        private bool BGWarning()
        {
            DialogResult result = MessageBox.Show("This will clear anything you have drawn.", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
                return true;
            return false;
        }
    }
}
