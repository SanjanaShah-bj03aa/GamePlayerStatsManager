
using System.Collections.Generic;


namespace GamePlayerStatsManager.Interfaces
{
    public interface IRepository<T>
    {
        void Add(T item);
        void Update(T item);
        T GetById(int id);
        List<T> GetAll();
    }
}
