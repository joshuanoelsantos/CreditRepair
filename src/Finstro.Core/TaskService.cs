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
    }
}
