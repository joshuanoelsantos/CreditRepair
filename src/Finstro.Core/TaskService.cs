using Finstro.Core.Dtos;
using Finstro.Core.Interfaces;
using Finstro.Core.Models;
using System;
using System.Threading.Tasks;

namespace Finstro.Core
{
    public class TaskService
    {
        private readonly ITaskRepository _taskRepository;

        public TaskService(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public async Task<TaskItem> CreateTask(CreateTaskDto dto)
        {
            var item = new TaskItem()
            {
                Id = Guid.NewGuid(),

                Title = dto.Title,
                Description = dto.Description,

                Status = Enums.TaskStatus.Pending,
                CreatedAt = DateTime.Now,
            };

            await _taskRepository.Create(item);

            return item;
        }

        public async Task<TaskItem> GetTaskById(Guid id)
        {
            return await _taskRepository.GetById(id);
        }

        public async Task<TaskItem> UpdateTask(Guid id, UpdateTaskDto dto)
        {
            var task = await GetTaskById(id);

            task.Title = dto.Title;
            task.Description = dto.Description;
            task.Status = dto.Status;

            await _taskRepository.Update(task);

            return task;
        }
    }
}
