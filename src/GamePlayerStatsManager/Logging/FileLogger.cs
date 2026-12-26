using System;
using GamePlayerStatsManager.Interfaces;
using System.IO;


namespace GamePlayerStatsManager.Logging
{
    public class FileLogger : ILogger
    {
        private readonly string _filePath = "log.txt";

        public void LogAction(string Message)
        {

            string line = DateTime.Now + " | Action | " + Message + Environment.NewLine;
            File.AppendAllText(_filePath, line);

        }


        public void LogError(string Message)
        {
            string line = DateTime.Now + " | Error | " + Message + Environment.NewLine;
            File.AppendAllText(_filePath, line);
        }
    }
}
    


