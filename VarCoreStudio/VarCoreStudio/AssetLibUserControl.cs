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
    public partial class AssetLibUserControl : UserControl
    {
        public AssetLibUserControl()
        {
            InitializeComponent();

            largeImageList.ImageSize = new Size(200, 200);
            largeImageList.ColorDepth = ColorDepth.Depth32Bit;

            this.SizeChanged += AssetLibUserControl_SizeChanged;
            ResizeControls();
        }

        private void importButton_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog file = new OpenFileDialog())
            {
                file.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
                file.Multiselect = true;

                if (file.ShowDialog() == DialogResult.OK)
                {
                    foreach (string sourcePath in file.FileNames)
                    {
                        string fileName = Path.GetFileName(sourcePath);
                        string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(sourcePath);
                        var images = ImageDBCreate.GetAllImages();

                        ImageRecord existingImage = images.FirstOrDefault(image =>
                            image.ImageName.Equals(fileName, StringComparison.OrdinalIgnoreCase)
                            && image.ImageType == "Imported");

                        if (existingImage != null && !BGWarning())
                            continue;

                        string folder = Path.Combine(ImageDBCreate.GetSpritesFolder(), "ImportedSprites");
                        Directory.CreateDirectory(folder);

                        string destinationPath = existingImage != null
                            ? ImageDBCreate.GetAbsolutePath(existingImage.ImagePath)
                            : Path.Combine(folder, fileName);

                        if (Path.GetFullPath(sourcePath).Equals(Path.GetFullPath(destinationPath), StringComparison.OrdinalIgnoreCase))
                            continue;

                        File.Copy(sourcePath, destinationPath, true);

                        if(existingImage == null)
                        {
                            ImageDBCreate.AddImage(new ImageRecord
                            {
                                ImageName = fileNameWithoutExtension,
                                ImagePath = Path.Combine("Sprites", "ImportedSprites", fileName),
                                ImageType = "Imported",
                                DateAdded = DateTime.Now.ToString("yyyy-MM-dd")
                            });
                        }
                        else
                        {
                            existingImage.DateAdded = DateTime.Now.ToString("yyyy-MM-dd");
                            ImageDBCreate.UpdateImage(existingImage);
                        }
                    }
                    MessageBox.Show("Images imported successfully");
                }
            }
        }

        private void viewButton_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog file = new OpenFileDialog())
            {
                file.InitialDirectory = Path.Combine(ImageDBCreate.GetSpritesFolder(), "ImportedSprites");
                file.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

                if (file.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (Image source = Image.FromFile(file.FileName))
                        {
                            Bitmap copy = new Bitmap(source);

                            imagePictureBox.Image?.Dispose();
                            imagePictureBox.Image = copy;
                        }
                    }
                    catch (OutOfMemoryException)
                    {
                        MessageBox.Show("Unable to load image. The file may be corrupted or unsupported.");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
            }

        }

        private void removeButton_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog file = new OpenFileDialog())
            {
                file.InitialDirectory = Path.Combine(ImageDBCreate.GetSpritesFolder(), "ImportedSprites");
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
                            && image.ImageType == "Imported");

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

        private bool BGWarning()
        {
            DialogResult result = MessageBox.Show("This file name already exists. Are you sure you want to overwrite.", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if(result == DialogResult.Yes)
                return true;
            return false;
        }

        private void AssetLibUserControl_SizeChanged(object sender, EventArgs e)
        {
            ResizeControls();
            this.Refresh();
        }

        private void ResizeControls()
        {
            int w = this.ClientSize.Width;
            int h = this.ClientSize.Height;

            int margin = 25;
            int buttonPanelH = Math.Max(90, h / 5);

            // View Panel Auto Resize
            int listW = Math.Max(100, w - (margin * 2));
            int listH = Math.Max(100, h - buttonPanelH - 47);

            viewPanel.Size = new Size(listW, listH);
            viewPanel.Location = new Point(margin, margin);

            // PictureBox Auto Resize
            imagePictureBox.Location = viewPanel.DisplayRectangle.Location;
            imagePictureBox.Size = viewPanel.DisplayRectangle.Size;

            // Button Panel Auto Resize
            buttonPanel.Size = new Size(w, buttonPanelH);
            buttonPanel.Location = new Point(0, viewPanel.Bottom + 22);

            // Buttons Auto Resize
            int buttonW = Math.Max(75, w / 9);
            int buttonH = Math.Max(25, h / 20);

            importButton.Size = new Size(buttonW, buttonH);
            importButton.Location = new Point(18, 22);

            viewButton.Size = new Size(buttonW, buttonH);
            viewButton.Location = new Point(importButton.Right + 28, 22);

            removeButton.Size = new Size(buttonW, buttonH);
            removeButton.Location = new Point(viewButton.Right + 28, 22);
        }
    }
}
