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
        public void RecordGameplay(int playerId, int gameId, double hours, int score)
        {
            _playerRepository.GetById(playerId);
            _gameRepository.GetById(gameId);

            if (hours <= 0 || score < 0)
            {
                throw new ValidationException();
            }

            PlayerGameStats? stats = null;
            foreach (PlayerGameStats s in _statsRepository.GetAll())
            {
                if (s.PlayerId == playerId && s.GameId == gameId)
                {
                    stats = s;
                }
                if (stats == null)
                {
                    stats = new PlayerGameStats(playerId, gameId);
                    _statsRepository.Add(stats);
                }

                stats.AddPlayTime(hours);
                stats.UpdateHighScore(score);
                _statsRepository.Update(stats);
            }

            _logger.LogAction("Gameplay recorded");
        }

    }
}
