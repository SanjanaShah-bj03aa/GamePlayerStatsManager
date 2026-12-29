using System.Collections.Generic;
using GamePlayerStatsManager.Domain;
using GamePlayerStatsManager.Exceptions;
using GamePlayerStatsManager.Interfaces;


namespace GamePlayerStatsManager.Managers
{
    public class GameLibraryManager
    {
        private readonly IRepository<Game> _repository;
        private readonly ILogger _logger;

        public GameLibraryManager(IRepository<Game> repository,ILogger logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public void AddGame(Game game)
        {
            if (string.IsNullOrWhiteSpace(game.Title))
            {
                throw new ValidationException();
            }

            _repository.Add(game);
            _logger.LogAction("Game added");
        }

        public List<Game> ListGames()
        {
            return _repository.GetAll();
        }

        public Game FindGame(string title)
        {
            List<Game> games = _repository.GetAll();
            foreach (Game g in games)
            {
                if (g.Title == title)
                {
                    return g;
                }
            }
            throw new GameNotFoundException();
        }

        public void EditGame(Game game)
        {
            if (string.IsNullOrWhiteSpace(game.Title))
            {
                throw new ValidationException();
            }

            _repository.Update(game);
            _logger.LogAction("Game updated");
        }
    }
    }

