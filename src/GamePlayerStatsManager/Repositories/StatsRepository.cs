using GamePlayerStatsManager.Domain;
using GamePlayerStatsManager.Exceptions;
using GamePlayerStatsManager.Interfaces;
using System.Collections.Generic;
using System.Text.Json;

namespace GamePlayerStatsManager.Repositories
{
    public class StatsRepository : IRepository<PlayerGameStats>
    {
        private readonly IFileStorage _storage;
        private readonly string _fileName = "stats.json";

        public StatsRepository(IFileStorage storage)
        {
            _storage = storage;
        }
        public void Add(PlayerGameStats item)
        {
            List<PlayerGameStats> players = GetAll();
            item.Id = players.Count + 1;
            players.Add(item);
            string json = JsonSerializer.Serialize(players);
            _storage.Write(_fileName, json);
        }

        public List<PlayerGameStats> GetAll()
        {
            string json = _storage.Read(_fileName);

            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<PlayerGameStats>();
            }

            List<PlayerGameStats>? players = JsonSerializer.Deserialize<List<PlayerGameStats>>(json);
            return players ?? new List<PlayerGameStats>();
        }
        

        public PlayerGameStats GetById(int id)
        {
            List<PlayerGameStats> players = GetAll();
            foreach (PlayerGameStats p in players)

            {
                if (p.Id == id)
                {
                    return p;
                }
            }
            throw new ValidationException();
        }

        public void Update(PlayerGameStats item)
        {
            List<PlayerGameStats> players = GetAll();
            for (int i = 0; i < players.Count; i++)
            {
                if (players[i].Id == item.Id)
                {
                    players[i] = item;
                    string json = JsonSerializer.Serialize(players);
                    _storage.Write(_fileName, json);
                    return;
                }
            }
            throw new ValidationException();
        }
    }
}
