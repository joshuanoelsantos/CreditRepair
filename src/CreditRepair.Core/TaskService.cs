using CreditRepair.Core.Dtos;
using CreditRepair.Core.Exceptions;
using CreditRepair.Core.Interfaces;
using CreditRepair.Core.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CreditRepair.Core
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

            var item = new TaskItem()
            {
                Title = dto.Title,
                Description = dto.Description,

                Status = Enums.TaskStatus.Pending,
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
