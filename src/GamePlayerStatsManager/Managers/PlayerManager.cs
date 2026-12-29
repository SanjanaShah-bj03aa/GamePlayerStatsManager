using System.Collections.Generic;
using GamePlayerStatsManager.Domain;
using GamePlayerStatsManager.Exceptions;
using GamePlayerStatsManager.Interfaces;


namespace GamePlayerStatsManager.Managers
{
    public class PlayerManager
    {
        private readonly IRepository<Player> _repository;
        private readonly ILogger _logger;

        public PlayerManager(IRepository<Player> repository,ILogger logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public void RegisterPlayer(Player player)
        {
            if (string.IsNullOrWhiteSpace(player.Username))
            {
                throw new ValidationException();
            }

            _repository.Add(player);
            _logger.LogAction("Player registered");
        }

        public List<Player> ListPlayers()
        {
            return _repository.GetAll();
        }
    }
}
