using System;

namespace GamePlayerStatsManager.Domain
{
    public abstract class BaseEntity
    {
        public int Id {  get; set; }
        public DateTime CreatedAt { get; set; }

        public int GetId () { return Id; }
    }
}

 