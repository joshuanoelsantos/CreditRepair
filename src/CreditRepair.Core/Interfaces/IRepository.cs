using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CreditRepair.Core.Interfaces
{
    public interface IRepository<T>
    {
        Task<List<T>> GetAll();
        Task<T> GetById(Guid id);
        Task Create(T item);
        Task Update(T item);
        Task Delete(Guid id);
    }
}
