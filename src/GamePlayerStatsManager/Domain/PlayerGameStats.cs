using System;

namespace GamePlayerStatsManager.Domain
{
    public class PlayerGameStats : BaseEntity
    {
        public int PlayerId { get; set; }
        public int GameId { get; set; }
        public double HoursPlayed { get; set; }
        public int HighScore { get; set; }
        public DateTime LastPlayed { get; set; }


        public PlayerGameStats(int playerId, int gameId)
        {
            PlayerId = playerId;
            GameId = gameId;
            LastPlayed = DateTime.Now;
        }

        public void AddPlayTime(double hours)
        {
            HoursPlayed = HoursPlayed + hours;
            LastPlayed = DateTime.Now;
        }
        public void UpdateHighScore(int score)
        {
            if (score > HighScore)
            {
                HighScore = score;
            }
        }
    }
}
