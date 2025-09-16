using Finstro.Core.Dtos;
using Finstro.Core.Exceptions;
using Finstro.Core.Interfaces;
using Finstro.Core.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Finstro.Core
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _taskRepository;

        public TaskService(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public async Task<TaskItem> CreateTask(CreateTaskModel dto)
        {
            if (dto is null) throw new DomainValidationException("Invalid task.");
            if (string.IsNullOrWhiteSpace(dto.Title)) throw new DomainValidationException("Title cannot be empty.");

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
            var task = await _taskRepository.GetById(id);

            if (task is null)
            {
                throw new EntityNotFoundException(nameof(TaskItem));
            }

            return task;
        }

        public async Task<TaskItem> UpdateTask(Guid id, UpdateTaskModel dto)
        {
            if (dto is null) throw new DomainValidationException("Invalid task.");

            ValidateTaskStatus(dto.Status);

            var task = await GetTaskById(id);

            task.Title = dto.Title;
            task.Description = dto.Description;
            task.Status = (Enums.TaskStatus)dto.Status;

            await _taskRepository.Update(task);

            return task;
        }

        public async Task<List<TaskItem>> GetAll()
        {
            return await _taskRepository.GetAll();
        }

        public async Task<List<TaskItem>> GetFilteredTasks(int status)
        {
            ValidateTaskStatus(status);

            var taskStatus = (Enums.TaskStatus)status;

            return await _taskRepository.GetByStatus(taskStatus);
        }

        public async Task DeleteTask(Guid id)
        {
            var task = await _taskRepository.GetById(id);

            if (task is null)
            {
                throw new EntityNotFoundException(nameof(TaskItem));
            }

            await _taskRepository.Delete(id);
        }

        private void ValidateTaskStatus(int status)
        {
            if (!Enum.IsDefined(typeof(Enums.TaskStatus), status))
            {
                throw new DomainValidationException($"Invalid value for {nameof(TaskItem.Status)}");
            }
        }
    }
}
