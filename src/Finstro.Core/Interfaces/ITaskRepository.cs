using Finstro.Core.Models;
using System;
using System.Threading.Tasks;

namespace Finstro.Core.Interfaces
{
    public interface ITaskRepository
    {
        Task Create(TaskItem item);
        Task<TaskItem> GetById(Guid id);
        Task Update(TaskItem item);
        Task<TaskItem> GetFilteredTasks(Enums.TaskStatus taskStatus);
        Task Delete(Guid id);
    }
}