using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace VarCoreStudio
{
    public partial class SpriteConverter : UserControl
    {
        private string folderPath;
        private List<SheetPage> pages = new List<SheetPage>();

        private class SheetPage
        {
            public Size TileSize;
            public int Columns;
            public List<string> Files = new List<string>();
        }

        public SpriteConverter()
        {
            InitializeComponent();
        }

        private void OpenFolder(object sender, EventArgs e)
        {
            using (var dialog = new FolderBrowserDialog())
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                folderPath = dialog.SelectedPath;
                folderLabel.Text = folderPath;
                convertButton.Enabled = true;
                ClearPages();
            }
        }

        private void ClearPages()
        {
            pageList.Items.Clear();
            pages.Clear();
            saveButton.Enabled = false;
            SetPreview(null);
        }

        private void ResolutionChanged(object sender, EventArgs e)
        {
            ClearPages();
        }

        private void ConvertFolder(object sender, EventArgs e)
        {
            ClearPages();
            try
            {
                pages = PlanSheets(folderPath, (int)maxWidth.Value, (int)maxHeight.Value);
                if (pages.Count == 0)
                {
                    MessageBox.Show(this, "No PNG images found in this folder.");
                    return;
                }
                for (int i = 0; i < pages.Count; i++)
                {
                    Size tile = pages[i].TileSize;
                    pageList.Items.Add($"Sheet {i + 1} of {pages.Count}  ({tile.Width} x {tile.Height} tiles)");
                }
                pageList.SelectedIndex = 0;
            }
            catch (Exception error)
            {
                MessageBox.Show(this, error.Message, "Could not convert folder");
            }
        }

        private static List<SheetPage> PlanSheets(string folder, int widthLimit, int heightLimit)
        {
            var files = Directory.GetFiles(folder, "*.png");
            Array.Sort(files, StringComparer.OrdinalIgnoreCase);
            var groups = new Dictionary<Size, List<string>>();
            foreach (string file in files)
            {
                Size size;
                using (var image = new Bitmap(file))
                    size = image.Size;

                if (size.Width > widthLimit || size.Height > heightLimit)
                    throw new InvalidDataException($"{Path.GetFileName(file)} is {size.Width} x {size.Height}. Choose a larger sheet size.");

                if (!groups.ContainsKey(size))
                    groups.Add(size, new List<string>());
                groups[size].Add(file);
            }

            var sheets = new List<SheetPage>();
            foreach (var group in groups.OrderBy(g => g.Key.Width).ThenBy(g => g.Key.Height))
            {
                Size tile = group.Key;
                int maxColumns = widthLimit / tile.Width;
                int maxRows = heightLimit / tile.Height;
                int capacity = maxColumns * maxRows;
                for (int first = 0; first < group.Value.Count; first += capacity)
                {
                    int count = Math.Min(capacity, group.Value.Count - first);
                    int columns = (int)Math.Ceiling(Math.Sqrt(count));
                    int neededColumns = (count + maxRows - 1) / maxRows;
                    columns = Math.Min(maxColumns, Math.Max(neededColumns, columns));
                    sheets.Add(new SheetPage
                    {
                        TileSize = tile,
                        Columns = columns,
                        Files = group.Value.GetRange(first, count)
                    });
                }
            }
            return sheets;
        }

        private static Bitmap DrawSheet(SheetPage page)
        {
            int rows = (page.Files.Count + page.Columns - 1) / page.Columns;
            var sheet = new Bitmap(page.Columns * page.TileSize.Width, rows * page.TileSize.Height);
            try
            {
                using (Graphics graphics = Graphics.FromImage(sheet))
                {
                    graphics.CompositingMode = System.Drawing.Drawing2D.CompositingMode.SourceCopy;
                    for (int i = 0; i < page.Files.Count; i++)
                    {
                        using (var tile = new Bitmap(page.Files[i]))
                        {
                            if (tile.Size != page.TileSize)
                                throw new InvalidDataException("An image changed size. Convert the folder again.");
                            int x = (i % page.Columns) * tile.Width;
                            int y = (i / page.Columns) * tile.Height;
                            graphics.DrawImage(tile, new Rectangle(x, y, tile.Width, tile.Height),
                                0, 0, tile.Width, tile.Height, GraphicsUnit.Pixel);
                        }
                    }
                }
                return sheet;
            }
            catch
            {
                sheet.Dispose();
                throw;
            }
        }

        private void ShowPage(object sender, EventArgs e)
        {
            if (pageList.SelectedIndex < 0) return;
            try
            {
                SetPreview(DrawSheet(pages[pageList.SelectedIndex]));
                saveButton.Enabled = true;
            }
            catch (Exception error)
            {
                SetPreview(null);
                saveButton.Enabled = false;
                MessageBox.Show(this, error.Message, "Could not preview sheet");
            }
        }

        private void SetPreview(Bitmap image)
        {
            Image previous = previewPictureBox.Image;
            previewPictureBox.Image = image;
            if (previous != null) previous.Dispose();
        }

        private void SaveSheets(object sender, EventArgs e)
        {
            using (var dialog = new FolderBrowserDialog())
            {
                dialog.Description = "Choose where to create the Spritesheets folder.";
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    string destination = WriteSheets(dialog.SelectedPath, pages);
                    MessageBox.Show(this, $"Saved {pages.Count} sheet(s) to {destination}");
                }
                catch (Exception error)
                {
                    MessageBox.Show(this, error.Message, "Could not save sheets");
                }
            }
        }

        private static string WriteSheets(string parent, List<SheetPage> sheets)
        {
            string destination = Path.Combine(parent, "Spritesheets");
            int number = 2;
            while (Directory.Exists(destination) || File.Exists(destination))
                destination = Path.Combine(parent, "Spritesheets-" + number++);

            string staging = Directory.CreateDirectory(Path.Combine(parent, Guid.NewGuid().ToString())).FullName;
            try
            {
                for (int i = 0; i < sheets.Count; i++)
                {
                    string name = $"sheet-{i + 1:D3}.png";
                    using (Bitmap sheet = DrawSheet(sheets[i]))
                        sheet.Save(Path.Combine(staging, name), ImageFormat.Png);
                }
                Directory.Move(staging, destination);
                return destination;
            }
            finally
            {
                if (Directory.Exists(staging)) Directory.Delete(staging, true);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) SetPreview(null);
            base.Dispose(disposing);
        }
    }
}
