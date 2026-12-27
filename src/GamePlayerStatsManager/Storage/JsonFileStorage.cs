using System.IO;
using GamePlayerStatsManager.Interfaces;
using GamePlayerStatsManager.Exceptions;

namespace GamePlayerStatsManager.Storage
{
    public class JsonFileStorage : IFileStorage
    {
        private readonly string _folder = "data";
        public string Read(string fileName)
        {
            try
            {
                string path = Path.Combine(_folder, fileName);
                if (!File.Exists(path))
                    return string.Empty;

                return File.ReadAllText(path);
            }
            catch(IOException)
            {
                throw new StorageException();
            }

        }

        public void Write(string fileName, string content)
        {
            try
            {
                Directory.CreateDirectory(_folder);
                string path = Path.Combine(_folder, fileName);
                File.WriteAllText(path, content);
            }
            catch (IOException)
            {
                throw new StorageException();
            }
        }
    }
}