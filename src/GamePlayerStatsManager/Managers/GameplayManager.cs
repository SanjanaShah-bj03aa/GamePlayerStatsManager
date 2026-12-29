using System.Collections.Generic;
using GamePlayerStatsManager.Domain;
using GamePlayerStatsManager.Exceptions;
using GamePlayerStatsManager.Interfaces;

namespace GamePlayerStatsManager.Managers
{
    public class GameplayManager
    {
        private readonly IRepository<Player> _playerRepository;
        private readonly IRepository<Game> _gameRepository;
        private readonly IRepository<PlayerGameStats> _statsRepository;
        private readonly ILogger _logger;

        public GameplayManager(
            IRepository<Player> playerRepository,
            IRepository<Game> gameRepository,
            IRepository<PlayerGameStats> statsRepository,
            ILogger logger)
        {
            _playerRepository = playerRepository;
            _gameRepository = gameRepository;
            _statsRepository = statsRepository;
            _logger = logger;
        }
    }
}
