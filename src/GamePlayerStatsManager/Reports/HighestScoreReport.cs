using System;
using System.Collections.Generic;
using GamePlayerStatsManager.Domain;
using GamePlayerStatsManager.Interfaces;

namespace GamePlayerStatsManager.Reports
{
    public class HighestScoreReport : IReport
    {
        private readonly IRepository<PlayerGameStats> _statsRepository;

        public HighestScoreReport(IRepository<PlayerGameStats> statsRepository)
        {
            _statsRepository = statsRepository;
        }

        public string GenerateReport()
        {
            List<PlayerGameStats> stats = _statsRepository.GetAll();
            stats.Sort((a, b) => b.HighScore.CompareTo(a.HighScore));

            string result = "Highest scores:" + Environment.NewLine;
            foreach (PlayerGameStats s in stats)
            {
                result = result + "Player " + s.PlayerId + " - " + s.HighScore + " points" + Environment.NewLine;
            }
            return result;
        }
    }
}
