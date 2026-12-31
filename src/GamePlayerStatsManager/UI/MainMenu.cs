using System;
using GamePlayerStatsManager.Domain;
using GamePlayerStatsManager.Interfaces;
using GamePlayerStatsManager.Managers;

namespace GamePlayerStatsManager.UI
{
    public class MainMenu
    {
        private readonly PlayerManager _playerManager;
        private readonly GameLibraryManager _gameManager;
        private readonly GameplayManager _gameplayManager;
        private readonly IReport _mostActiveReport;
        private readonly IReport _highestScoreReport;
        public MainMenu(PlayerManager playerManager, GameLibraryManager gameManager, GameplayManager gameplayManager, IReport mostActiveReport, IReport highestScoreReport)
        {
            _playerManager = playerManager;
            _gameManager = gameManager;
            _gameplayManager = gameplayManager;
            _mostActiveReport = mostActiveReport;
            _highestScoreReport = highestScoreReport;
        }
        public void Run()
        {
            bool running = true;
            while (running)
            {
                Console.WriteLine("1. Register player");
                Console.WriteLine("2. List players");
                Console.WriteLine("0. Exit");
                Console.Write("Choose: ");
                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "0":
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
        }



    }
}
