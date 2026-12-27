using System.IO;
using GamePlayerStatsManager.Interfaces;

namespace GamePlayerStatsManager.Storage
{
    public class JsonFileStorage : IFileStorage
    {
        private readonly string _folder = "data";
        public string Read(string fileName)
        {
            string path = Path.Combine(_folder, fileName);
            if (!File.Exists(path))
                return string.Empty;

            return File.ReadAllText(path);
        }

        public void Write(string fileName, string content)
        {
            Directory.CreateDirectory(_folder);
            string path = Path.Combine(_folder, fileName);
            File.WriteAllText(path, content);
        }
    }
}