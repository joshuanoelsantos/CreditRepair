using Finstro.Core.Dtos;
using Finstro.Core.Models;
using System;
using System.Threading.Tasks;

namespace Finstro.Core.Interfaces
{
    public interface ITaskService
    {
        Task<TaskItem> CreateTask(CreateTaskDto dto);
        Task Delete(Guid id);
        Task<TaskItem> GetFilteredTasks(int status);
        Task<TaskItem> GetTaskById(Guid id);
        Task<TaskItem> UpdateTask(Guid id, UpdateTaskDto dto);
    }
}