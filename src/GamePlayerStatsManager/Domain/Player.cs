using System;


namespace GamePlayerStatsManager.Domain
{
    public class Player : BaseEntity 
    {
        public string Username { get; set; }
        public DateTime DateJoined { get; set; }

        public Player(string username)
        {
            Username = username;
            DateJoined = DateTime.Now;
        }
    }
}
