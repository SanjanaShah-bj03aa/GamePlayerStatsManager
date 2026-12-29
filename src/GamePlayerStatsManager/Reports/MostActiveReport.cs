using System;
using System.Collections.Generic;
using GamePlayerStatsManager.Algorithms;
using GamePlayerStatsManager.Domain;
using GamePlayerStatsManager.Interfaces;

namespace GamePlayerStatsManager.Reports
{
    public class MostActiveReport : IReport
    {
        private readonly IRepository<PlayerGameStats> _statsRepository;

        public MostActiveReport(IRepository<PlayerGameStats> statsRepository)
        {
            _statsRepository = statsRepository;
        }

        public string GenerateReport()
        {
            List<PlayerGameStats> stats = _statsRepository.GetAll();
            SortHelper.SortByHoursDescending(stats);

            string result = "Most active players:" + Environment.NewLine;
            foreach (PlayerGameStats s in stats)
            {
                result = result + "Player " + s.PlayerId + " - " + s.HoursPlayed + " hours" + Environment.NewLine;
            }
            return result;
        }
    }
}
