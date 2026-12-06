using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace VarCoreStudio
{
    internal class ImageDBCreate
    {
        private static string rootFolder;
        private static string databaseFolder;
        private static string spritesFolder;
        private static string dbPath;

        public static void Initialize()
        {
            DirectoryInfo directory = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);

            while (directory != null)
            {
                string db = Path.Combine(directory.FullName, "Database");
                string sprites = Path.Combine(directory.FullName, "Sprites");

                if(Directory.Exists(db) && Directory.Exists(sprites))
                {
                    rootFolder = directory.FullName;
                    databaseFolder = db;
                    spritesFolder = sprites;
                    break;
                }
                directory = directory.Parent;
            }
            if (rootFolder == null)
                throw new DirectoryNotFoundException("Database and Sprites folders not found.");

            Directory.CreateDirectory(databaseFolder);
            Directory.CreateDirectory(spritesFolder);
            Directory.CreateDirectory(Path.Combine(spritesFolder, "ImportedSprites"));
            Directory.CreateDirectory(Path.Combine(spritesFolder, "SavedSprites"));
            dbPath = Path.Combine(databaseFolder, "Images.json");

            if (!File.Exists(dbPath))
                File.WriteAllText(dbPath, "{ \"Images\": [] }");
        }

        public static string GetSpritesFolder()
        {
            return spritesFolder;
        }

        public static string GetAbsolutePath(string relativePath)
        {
            return Path.Combine(rootFolder, relativePath);
        }

        public static List<ImageRecord> GetAllImages()
        {
            string json = File.ReadAllText(dbPath);
            ImageDB data = JsonConvert.DeserializeObject<ImageDB>(json);
            
            return data?.Images ?? new List<ImageRecord>();
        }

        public static void AddImage(ImageRecord image)
        {
            List<ImageRecord> images = GetAllImages();
            image.ImageID = images.Count == 0 ? 1 : images.Max(i => i.ImageID) + 1;

            images.Add(image);
            SaveImages(images);
        }

        public static void UpdateImage(ImageRecord updatedImage)
        {
            var images = GetAllImages();
            int index = images.FindIndex(image => image.ImageID == updatedImage.ImageID);

            if (index != -1)
            {
                images[index] = updatedImage;
                SaveImages(images);
            }
        }

        private static void SaveImages(List<ImageRecord> images)
        {
            ImageDB data = new ImageDB { Images = images };
            string json = JsonConvert.SerializeObject(data, Formatting.Indented);

            File.WriteAllText(dbPath, json);
        }

        public static void RemoveImage(ImageRecord image)
        {
            List<ImageRecord> images = GetAllImages();
            images.RemoveAll(i => i.ImageID == image.ImageID);

            SaveImages(images);
        }

        public class ImageDB
        {
            public List<ImageRecord> Images { get; set; } = new List<ImageRecord>();
        }
    }
}
