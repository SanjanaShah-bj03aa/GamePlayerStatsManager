using System;


namespace GamePlayerStatsManager.Domain
{
    public class Game : BaseEntity
    {
        public string Title { get; set; }
        public string Genre { get; set; }

        public Game(string title, string genre)
        {
            Title = title;
            Genre = genre;
        }
    }
}
