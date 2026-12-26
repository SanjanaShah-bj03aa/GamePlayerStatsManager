using System;

namespace GamePlayerStatsManager.Domain
{
    public abstract class BaseEntity
    {
        protected int Id {  get; set; }
        protected DateTime CreatedAt { get; set; }

        public int GetId () { return Id; }
    }
}


 