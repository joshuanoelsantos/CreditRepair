using Finstro.Core.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Finstro.Core.Interfaces
{
    public interface ITaskRepository
    {
        Task<List<TaskItem>> GetAll();
        Task<TaskItem> GetById(Guid id);
        Task Create(TaskItem item);
        Task Update(TaskItem item);
        Task Delete(Guid id);
        Task<List<TaskItem>> GetByStatus(Enums.TaskStatus taskStatus);
    }
}