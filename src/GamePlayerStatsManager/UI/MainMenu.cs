using System;
using GamePlayerStatsManager.Domain;
using GamePlayerStatsManager.Interfaces;
using GamePlayerStatsManager.Managers;
using GamePlayerStatsManager.Exceptions;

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
        private void RegisterPlayer()
        {
            Console.Write("Enter username: ");
            string? username = Console.ReadLine();

            try
            {
                _playerManager.RegisterPlayer(new Player(username ?? ""));
                Console.WriteLine("Player registered.");
            }
            catch (ValidationException)
            {
                Console.WriteLine("Invalid or duplicate username.");
            }
        }
        public void Run()
        {
            bool running = true;
            while (running)
            {
                Console.WriteLine("1. Register player");
                Console.WriteLine("2. List players");
                Console.WriteLine("3. Add game");
                Console.WriteLine("0. Exit");
                Console.Write("Choose: ");
                string? choice = Console.ReadLine();

                switch (choice)
                {

                    case "1":
                        RegisterPlayer();
                        break;
                    case "2":
                        ListPlayers();
                        break;
                    case "3":
                        AddGame();
                        break;
                    case "0":
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
        }
        private void ListPlayers()
        {
            var players = _playerManager.ListPlayers();
            if (players.Count == 0)
            {
                Console.WriteLine("No players yet.");
                return;
            }

            foreach (Player p in players)
            {
                Console.WriteLine(p.Id + " - " + p.Username);
            }
        }


            private void AddGame()
        {
            Console.Write("Enter title: ");
            string? title = Console.ReadLine();
            Console.Write("Enter genre: ");
            string? genre = Console.ReadLine();

            try
            {
                _gameManager.AddGame(new Game(title ?? "", genre ?? ""));
                Console.WriteLine("Game added.");
            }
            catch (ValidationException)
            {
                Console.WriteLine("Invalid game.");
            }
        }
    }
 }





