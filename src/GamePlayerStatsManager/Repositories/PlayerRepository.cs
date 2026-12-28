using GamePlayerStatsManager.Domain;
using GamePlayerStatsManager.Interfaces;
using System.Collections.Generic;
using System.Text.Json;

namespace GamePlayerStatsManager.Repositories
{
    public class PlayerRepository : IRepository<Player>
    {
        private readonly IFileStorage _storage;
        private readonly string _fileName = "players.json";

        public PlayerRepository(IFileStorage storage)
        {
            _storage = storage;
        }
        public void Add(Player item)
        {
            List<Player> players = GetAll();
            item.Id = players.Count + 1;
            players.Add(item);
            string json = JsonSerializer.Serialize(players);
            _storage.Write(_fileName, json);
        }

        public List<Player> GetAll()
        {
            string json = _storage.Read(_fileName);

            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<Player>();
            }

            List<Player>? players = JsonSerializer.Deserialize<List<Player>>(json);
            return players ?? new List<Player>();
        }

        public Player GetById(int id)
        {
            throw new NotImplementedException();
        }

        public void Update(Player item)
        {
            throw new NotImplementedException();
        }
    }
}
