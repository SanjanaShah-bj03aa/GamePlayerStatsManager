using System;


namespace GamePlayerStatsManager.Interfaces
{
    public interface IFileStorage
    {
        string Read(string fileName);
        void Write(string fileName, string content);
    }
}
