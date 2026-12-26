using System;
using System.Collections.Generic;
using System.Text;

namespace GamePlayerStatsManager.Interfaces
{
    public interface ILogger
    {
     void LogAction(string Message);
        void LogError(string Message);
    }
}
