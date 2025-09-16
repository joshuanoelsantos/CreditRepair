using Finstro.Core.Dtos;
using Finstro.Core.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Finstro.Core.Interfaces
{
    public interface ITaskService
    {
        Task<TaskItem> CreateTask(CreateTaskModel dto);
        Task DeleteTask(Guid id);
        Task<List<TaskItem>> GetFilteredTasks(int status);
        Task<TaskItem> GetTaskById(Guid id);
        Task<List<TaskItem>> GetAll();
        Task<TaskItem> UpdateTask(Guid id, UpdateTaskModel dto);
    }
}