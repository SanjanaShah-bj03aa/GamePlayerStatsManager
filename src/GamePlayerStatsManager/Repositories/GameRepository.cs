using GamePlayerStatsManager.Domain;
using GamePlayerStatsManager.Exceptions;
using GamePlayerStatsManager.Interfaces;
using System.Collections.Generic;
using System.Text.Json;

namespace GamePlayerStatsManager.Repositories
{
    public class GameRepository : IRepository<Game>
    {
        private readonly IFileStorage _storage;
        private readonly string _fileName = "games.json";

        public GameRepository(IFileStorage storage)
        {
            _storage = storage;
        }
        public void Add(Game item)
        {
            List<Game> games = GetAll();
            item.Id = games.Count + 1;
            games.Add(item);
            string json = JsonSerializer.Serialize(games);
            _storage.Write(_fileName, json);
        }

        public List<Game> GetAll()
        {
            string json = _storage.Read(_fileName);

            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<Game>();
            }

            List<Game>? games = JsonSerializer.Deserialize<List<Game>>(json);
            return games ?? new List<Game>();
        }

        public Game GetById(int id)
        {
            List<Game> games = GetAll();
            foreach (Game p in games)

            {
                if (p.Id == id)
                {
                    return p;
                }
            }
            throw new GameNotFoundException();
        }

        public void Update(Game item)
        {
            List<Game> games = GetAll();
            for (int i = 0; i < games.Count; i++)
            {
                if (games[i].Id == item.Id)
                {
                    games[i] = item;
                    string json = JsonSerializer.Serialize(games);
                    _storage.Write(_fileName, json);
                    return;
                }
            }
            throw new GameNotFoundException();
        }
    }
}
