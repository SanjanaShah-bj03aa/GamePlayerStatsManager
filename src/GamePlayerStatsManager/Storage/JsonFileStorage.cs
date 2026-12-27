using System.IO;
using GamePlayerStatsManager.Interfaces;

namespace GamePlayerStatsManager.Storage
{
    public class JsonFileStorage : IFileStorage
    {
        public string Read(string fileName)
        {
            if (!File.Exists(fileName))
                return string.Empty;

            return File.ReadAllText(fileName);
        }

        public void Write(string fileName, string content)
        {
            File.WriteAllText(fileName, content);
        }
    }
}