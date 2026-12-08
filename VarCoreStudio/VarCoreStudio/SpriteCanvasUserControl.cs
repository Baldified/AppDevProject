using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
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

            fileNameLabel.AutoSize = false;
            formatLabel.AutoSize = false;

            this.SizeChanged += SpriteCanvasUserControl_SizeChanged;
            ResizeControls();
        }

        private void InitializeToolMenus()
        {
            string language = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
            string settingsName = "";
            string resolutions = "";
            string brush = "";
            string bucket = "";
            string newsize = "";


            if (language == "en")
            {
                settingsName = "&Settings";
                resolutions = "Canvas resolutions";
                brush = "Brush";
                bucket = "Bucket Fill";
                newsize = "Size";
            }
            else if (language == "es")
            {
                settingsName = "&Configuración";
                resolutions = "Resoluciones del lienzo";
                brush = "Pincel";
                bucket = "Relleno";
                newsize = "Tamaño";
            }

            else if (CultureInfo.CurrentUICulture.Name == "fr-CA")
            {
                settingsName = "&Paramètres";
                resolutions = "Résolutions de la zone de dessin";
                brush = "Pinceau";
                bucket = "Remplissage";
                newsize = "Taille";
            }


            var settings = new ToolStripMenuItem(settingsName);
            menuStrip.Items.Add(settings);
            var resolutionMenu = new ToolStripMenuItem(resolutions);
            settings.DropDownItems.Add(resolutionMenu);
            foreach (Size size in CanvasResolutions)
                AddChoice(resolutionMenu, $"{size.Width} × {size.Height}", size == drawing.Size,
                    () => SetResolution(size));

            var brushMenu = new ToolStripMenuItem(brush);
            menuStrip.Items.Add(brushMenu);
            brushMenu.DropDownItems.Add(bucketFill);
            brushMenu.Text = bucket;
            var sizeMenu = new ToolStripMenuItem(newsize);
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
            if (string.IsNullOrWhiteSpace(fileNameTextBox.Text))
            {
                MessageBox.Show("Give the file a name.");
                return;
            }

            string fileName = fileNameTextBox.Text.Trim();
            var images = ImageDBCreate.GetAllImages();
            ImageRecord existingImage = null;

            foreach (ImageRecord image in images)
                if (image.ImageName.Equals(fileName, StringComparison.OrdinalIgnoreCase) && image.ImageType == "Sprite")
                {
                    if (!BGWarning("imagesave"))
                        return;
                    existingImage = image;
                    break;
                }

            using (SaveFileDialog saveFile = new SaveFileDialog())
            {
                saveFile.InitialDirectory = Path.Combine(ImageDBCreate.GetSpritesFolder(), "SavedSprites");
                saveFile.FileName = fileName + $".{format.ToString().ToLower()}";

                if (saveFile.ShowDialog() == DialogResult.OK)
                {
                    string folder = Path.Combine(ImageDBCreate.GetSpritesFolder(), "SavedSprites");
                    Directory.CreateDirectory(folder);

                    string destinationPath = existingImage != null 
                        ? ImageDBCreate.GetAbsolutePath(existingImage.ImagePath)
                        : Path.Combine(folder, Path.GetFileName(saveFile.FileName));

                    drawing.Save(destinationPath, format);

                    if(existingImage == null)
                    {
                        ImageDBCreate.AddImage(new ImageRecord
                        {
                            ImageName = fileName,
                            ImagePath = Path.Combine("Sprites", "SavedSprites", Path.GetFileName(destinationPath)),
                            ImageType = "Sprite",
                            DateAdded = DateTime.Now.ToString("yyyy-MM-dd")
                        });
                    }
                    else
                    {
                        existingImage.DateAdded = DateTime.Now.ToString("yyyy-MM-dd");
                        ImageDBCreate.UpdateImage(existingImage);
                    }

                    MessageBox.Show("Sprite saved successfully");
                }
            }
        }

        private void formatComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (formatComboBox.SelectedIndex)
            {
                case 0: format = ImageFormat.Png; break;
                case 1: format = ImageFormat.Jpeg; break;
                case 2: format = ImageFormat.Jpeg; break;
                case 3: format = ImageFormat.Bmp; break;
            }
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
            if(BGWarning("background"))
            {
                ClearBackground();
                whiteBackgroundMenuItem.Checked = true;
                SelectBackground();
            }
        }

        private void blackBackgroundMenuItem_Click(object sender, EventArgs e)
        {
            if (BGWarning("background"))
            {
                ClearBackground();
                blackBackgroundMenuItem.Checked = true;
                SelectBackground();
            }
        }

        private void transparentBackgroundMenuItem_Click(object sender, EventArgs e)
        {
            if (BGWarning("background"))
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

        private void removeButton_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog file = new OpenFileDialog())
            {
                file.InitialDirectory = Path.Combine(ImageDBCreate.GetSpritesFolder(), "SavedSprites");
                file.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
                file.Multiselect = true;

                if (file.ShowDialog() == DialogResult.OK)
                {
                    foreach (string sourcePath in file.FileNames)
                    {
                        string fileName = Path.GetFileNameWithoutExtension(sourcePath);
                        var images = ImageDBCreate.GetAllImages();

                        var existingImage = images.FirstOrDefault(image =>
                            image.ImageName.Equals(fileName, StringComparison.OrdinalIgnoreCase)
                            && image.ImageType == "Sprite");

                        if (existingImage != null)
                        {
                            string imagePath = ImageDBCreate.GetAbsolutePath(existingImage.ImagePath);

                            if (File.Exists(imagePath))
                                File.Delete(imagePath);

                            ImageDBCreate.RemoveImage(existingImage);
                        }
                    }

                    MessageBox.Show("Images removed successfully.");
                }
            }
        }

        private bool BGWarning(string type)
        {
            DialogResult result = DialogResult.No;
            if (type.Equals("background"))
                result = MessageBox.Show("This will clear anything you have drawn.", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            else if(type.Equals("imagesave"))
                 result = MessageBox.Show("This file name already exists. Are you sure you want to overwrite.", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
                return true;
            return false;
        }
        private void SpriteCanvasUserControl_SizeChanged(object sender, EventArgs e)
        {
            ResizeControls();
            this.Refresh();
        }

        private void ResizeControls()
        {
            int w = this.ClientSize.Width;
            int h = this.ClientSize.Height;

            // MenuStrip Auto Resize
            menuStrip.Location = new Point(0, 0);
            menuStrip.Width = w;

            // PictureBox Auto Resize
            int canvasW = Math.Max(100, ((w / 100) * 93));
            int canvasH = Math.Max(100, ((h / 100) * 65));

            spriteCanvasPictureBox.Size = new Size(canvasW, canvasH);
            spriteCanvasPictureBox.Location = new Point(
                Math.Max(0, (w - canvasW) / 2),
                menuStrip.Bottom + 2
            );

            // Position of Bottom Controls
            int bottomY = ((h / 100) * 74);

            // Clear Button Auto Resize
            int buttonW = Math.Max(50, ((w / 1000) * 85));
            int buttonH = Math.Max(25, ((h / 100) * 6));

            clearButton.Size = new Size(buttonW, buttonH);
            clearButton.Location = new Point(
                (w / 100),
                bottomY
            );

            // Save Button Auto Resize
            saveButton.Size = new Size(buttonW, buttonH);
            saveButton.Location = new Point(
                ((w / 100) * 10),
                bottomY
            );

            // Remove Button Auto Resize
            removeButton.Size = new Size(buttonW + 15, buttonH);
            removeButton.Location = new Point(
                ((w / 100) * 19),
                bottomY
            );

            // File Name Label
            fileNameLabel.AutoSize = true;

            fileNameLabel.Location = new Point(
                ((w / 100) * 33),
                bottomY + (buttonH - fileNameLabel.Height) / 2
            );

            // File Name TextBox
            int textBoxW = Math.Max(70, ((w / 100) * 15));

            fileNameTextBox.Width = textBoxW;

            fileNameTextBox.Location = new Point(
                fileNameLabel.Right + 5,
                fileNameLabel.Top + (fileNameLabel.Height - fileNameTextBox.Height) / 2
            );

            // Format Label
            formatLabel.AutoSize = true;

            formatLabel.Location = new Point(
                ((w / 100) * 68),
                bottomY + (buttonH - formatLabel.Height) / 2
            );

            // Format ComboBox
            int comboW = Math.Max(80, ((w / 100) * 18));

            formatComboBox.Width = comboW;

            formatComboBox.Location = new Point(
                formatLabel.Right + 5,
                formatLabel.Top + (formatLabel.Height - formatComboBox.Height) / 2
            );
        }
    }
}
