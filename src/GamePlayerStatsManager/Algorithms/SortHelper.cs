using GamePlayerStatsManager.Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace GamePlayerStatsManager.Algorithms
{
    public static class SortHelper
    {
        public static void SortByHoursDescending(List<PlayerGameStats> stats)
        {
            for (int i = 0; i < stats.Count - 1; i++)
            {
                for (int j = 0; j < stats.Count - 1 - i; j++)
                {
                    if (stats[j].HoursPlayed < stats[j + 1].HoursPlayed)
                    {
                        PlayerGameStats temp = stats[j];
                        stats[j] = stats[j + 1];
                        stats[j + 1] = temp;
                    }
                }
            }
        }
    }
}
