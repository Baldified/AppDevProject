using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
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
        private Color drawingColor = Color.Black; //DEFAULT
        Bitmap drawing;
        Graphics g;
        string fileName;
        private static readonly Size[] CanvasResolutions =
        {
            new Size(618, 327), new Size(16, 16), new Size(32, 32),
            new Size(64, 64), new Size(128, 128), new Size(256, 256)
        };
        private static readonly int[] BrushSizes = { 1, 2, 3, 5, 8, 16 };
        private int brushSize = 5;
        private readonly ToolStripMenuItem bucketFill = new ToolStripMenuItem("Bucket Fill")
        {
            CheckOnClick = true,
            ShortcutKeys = Keys.Alt | Keys.B
        };
        private MouseButtons strokeButton;
        private Point lastPixel;

        public SpriteCanvasUserControl()
        {

            InitializeComponent();
            SetResolution(CanvasResolutions[0]);
            formatComboBox.SelectedIndex = 0;
            transparentBackgroundMenuItem.Checked = true;
            spriteCanvasPictureBox.Cursor = Cursors.Cross;
            spriteCanvasPictureBox.Paint += PaintPreview;
            spriteCanvasPictureBox.MouseCaptureChanged += (sender, e) => strokeButton = MouseButtons.None;

            InitializeToolMenus();
        }

        private void InitializeToolMenus()
        {
            var settings = new ToolStripMenuItem("&Settings");
            menuStrip1.Items.Add(settings);
            var resolutionMenu = new ToolStripMenuItem("Canvas resolution");
            settings.DropDownItems.Add(resolutionMenu);
            foreach (Size size in CanvasResolutions)
                AddChoice(resolutionMenu, $"{size.Width} × {size.Height}", size == drawing.Size,
                    () => SetResolution(size));

            var brushMenu = new ToolStripMenuItem("Brush");
            menuStrip1.Items.Add(brushMenu);
            brushMenu.DropDownItems.Add(bucketFill);
            var sizeMenu = new ToolStripMenuItem("Size");
            brushMenu.DropDownItems.Add(sizeMenu);
            foreach (int size in BrushSizes)
                AddChoice(sizeMenu, $"{size} px", size == brushSize, () => brushSize = size);
        }

        private static void AddChoice(ToolStripMenuItem menu, string label, bool selected, Action select)
        {
            var item = new ToolStripMenuItem(label) { Checked = selected };
            menu.DropDownItems.Add(item);
            item.Click += (sender, e) =>
            {
                if (item.Checked) return;
                select();
                foreach (ToolStripMenuItem choice in menu.DropDownItems)
                    choice.Checked = choice == item;
            };
        }

        private void SetResolution(Size size)
        {
            var resized = new Bitmap(size.Width, size.Height);
            var graphics = Graphics.FromImage(resized);
            graphics.CompositingMode = CompositingMode.SourceCopy;
            if (drawing != null)
            {
                DrawScaledSprite(graphics, new Rectangle(Point.Empty, size));
                g.Dispose();
                drawing.Dispose();
            }
            drawing = resized;
            g = graphics;
            spriteCanvasPictureBox.Invalidate();
        }

        private Rectangle PreviewBounds()
        {
            Size area = spriteCanvasPictureBox.ClientSize;
            double scale = Math.Min((double)area.Width / drawing.Width, (double)area.Height / drawing.Height);
            int width = Math.Max(1, (int)Math.Round(drawing.Width * scale));
            int height = Math.Max(1, (int)Math.Round(drawing.Height * scale));
            return new Rectangle((area.Width - width) / 2, (area.Height - height) / 2, width, height);
        }

        private void PaintPreview(object sender, PaintEventArgs e)
        {
            Rectangle bounds = PreviewBounds();
            e.Graphics.Clear(SystemColors.ControlDark);
            e.Graphics.FillRectangle(SystemBrushes.Window, bounds);
            DrawScaledSprite(e.Graphics, bounds);
        }

        private void DrawScaledSprite(Graphics graphics, Rectangle bounds)
        {
            graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
            graphics.PixelOffsetMode = PixelOffsetMode.Half;
            graphics.DrawImage(drawing, bounds, 0, 0, drawing.Width, drawing.Height, GraphicsUnit.Pixel);
        }

        private Point ToPixel(Point point, Rectangle bounds)
        {
            return new Point((int)Math.Floor((point.X - bounds.X) * (double)drawing.Width / bounds.Width),
                (int)Math.Floor((point.Y - bounds.Y) * (double)drawing.Height / bounds.Height));
        }

        private void spriteCanvasPictureBox_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left && e.Button != MouseButtons.Right) return;
            Rectangle bounds = PreviewBounds();
            if (!bounds.Contains(e.Location)) return;
            Point pixel = ToPixel(e.Location, bounds);
            if (bucketFill.Checked && e.Button == MouseButtons.Left)
            {
                FillRegion(pixel);
                return;
            }
            spriteCanvasPictureBox.Capture = true;
            strokeButton = e.Button;
            lastPixel = pixel;
            DrawStroke(lastPixel);
        }

        private void spriteCanvasPictureBox_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button != strokeButton) return;
            DrawStroke(ToPixel(e.Location, PreviewBounds()));
            strokeButton = MouseButtons.None;
            spriteCanvasPictureBox.Capture = false;
        }

        private void spriteCanvasPictureBox_MouseMove(object sender, MouseEventArgs e)
        {
            if (strokeButton != MouseButtons.None)
                DrawStroke(ToPixel(e.Location, PreviewBounds()));
        }

        private Color BackgroundColor
        {
            get
            {
                if (whiteBackgroundMenuItem.Checked) return Color.White;
                if (blackBackgroundMenuItem.Checked) return Color.Black;
                return Color.Transparent;
            }
        }

        private void FillRegion(Point start)
        {
            Color target = drawing.GetPixel(start.X, start.Y);
            if (target.ToArgb() == drawingColor.ToArgb()) return;

            var pending = new Queue<Point>();
            FillPixel(start.X, start.Y);
            while (pending.Count > 0)
            {
                Point point = pending.Dequeue();
                FillPixel(point.X - 1, point.Y);
                FillPixel(point.X + 1, point.Y);
                FillPixel(point.X, point.Y - 1);
                FillPixel(point.X, point.Y + 1);
            }
            spriteCanvasPictureBox.Invalidate();

            void FillPixel(int x, int y)
            {
                if (x < 0 || y < 0 || x >= drawing.Width || y >= drawing.Height) return;
                Color pixel = drawing.GetPixel(x, y);
                if (pixel.ToArgb() != target.ToArgb() && !(pixel.A == 0 && target.A == 0)) return;

                drawing.SetPixel(x, y, drawingColor);
                pending.Enqueue(new Point(x, y));
            }
        }

        private void DrawStroke(Point pixel)
        {
            Color ink = strokeButton == MouseButtons.Right ? BackgroundColor : drawingColor;
            int dx = pixel.X - lastPixel.X;
            int dy = pixel.Y - lastPixel.Y;
            int steps = Math.Max(Math.Abs(dx), Math.Abs(dy));
            using (var brush = new SolidBrush(ink))
            {
                for (int i = 0; i <= steps; i++)
                {
                    double fraction = steps == 0 ? 0 : (double)i / steps;
                    int x = lastPixel.X + (int)Math.Round(dx * fraction);
                    int y = lastPixel.Y + (int)Math.Round(dy * fraction);
                    g.FillRectangle(brush, x - brushSize / 2, y - brushSize / 2, brushSize, brushSize);
                }
            }
            lastPixel = pixel;
            spriteCanvasPictureBox.Invalidate();
        }

        private void saveButton_Click(object sender, EventArgs e)
        {

            if (drawing == null)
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
            g.Clear(BackgroundColor);
            spriteCanvasPictureBox.Invalidate();
        }

        private void colorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var dialog = new ColorPaletteForm(drawingColor))
            {
                if (dialog.ShowDialog(FindForm()) == DialogResult.OK)
                    drawingColor = dialog.SelectedColor;
            }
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
            g.Clear(BackgroundColor);
            spriteCanvasPictureBox.Invalidate();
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
