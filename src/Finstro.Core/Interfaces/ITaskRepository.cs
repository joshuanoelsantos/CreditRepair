using Finstro.Core.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Finstro.Core.Interfaces
{
    public interface ITaskRepository : IRepository<TaskItem>
    {
        Task<List<TaskItem>> GetByStatus(Enums.TaskStatus taskStatus);
    }
}