using CreditRepair.Core.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CreditRepair.Core.Interfaces
{
    public interface ITaskRepository : IRepository<TaskItem>
    {
        Task<List<TaskItem>> GetByStatus(Enums.TaskStatus taskStatus);
    }
}