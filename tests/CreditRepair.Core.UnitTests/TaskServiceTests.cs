using CreditRepair.Core.Dtos;
using CreditRepair.Core.Exceptions;
using CreditRepair.Core.Interfaces;
using CreditRepair.Core.Models;
using Moq;

namespace CreditRepair.Core.UnitTests
{
    [TestClass]
    public sealed class TaskServiceTests
    {
        [TestMethod]
        public async Task CreateTask_ShouldSaveCorrectData()
        {
            var item = new CreateTaskModel()
            {
                Title = "Test Title",
                Description = "Test Description",
            };

            var taskRepositoryMock = new Mock<ITaskRepository>();

            var taskService = new TaskService(taskRepositoryMock.Object);

            var task = await taskService.CreateTask(item);

            Assert.IsNotNull(task);
            Assert.AreEqual(item.Title, task.Title);
            Assert.AreEqual(item.Description, task.Description);
            Assert.AreEqual(Enums.TaskStatus.Pending, task.Status);

            Assert.IsFalse(string.IsNullOrEmpty(task.Id.ToString()));
            Assert.AreNotEqual(default, task.CreatedAt);

            taskRepositoryMock.Verify(r => r.Create(
                It.Is<TaskItem>(t => t.Title == item.Title && t.Description == item.Description)
            ), Times.Once);

        }


        [TestMethod]
        public async Task UpdateTask_ShouldSaveCorrectData()
        {
            var item = new UpdateTaskModel()
            {
                Title = "Test Title",
                Description = "Test Description",
                Status = 2
            };

            var taskItem = new TaskItem();
            Guid taskId = taskItem.Id;

            var taskRepositoryMock = new Mock<ITaskRepository>();
            taskRepositoryMock.Setup(x => x.GetById(taskId)).ReturnsAsync(taskItem);

            var taskService = new TaskService(taskRepositoryMock.Object);

            var task = await taskService.UpdateTask(taskId, item);

            Assert.IsNotNull(task);
            Assert.AreEqual(item.Title, task.Title);
            Assert.AreEqual(item.Description, task.Description);
            Assert.AreEqual(item.Status, (int)task.Status);

            Assert.AreEqual(taskId, task.Id);

            taskRepositoryMock.Verify(x => x.GetById(taskId));
            taskRepositoryMock.Verify(r => r.Update(
                It.Is<TaskItem>(t => t.Title == item.Title && t.Description == item.Description)
            ), Times.Once);

        }

        [TestMethod]
        public async Task CreateTask_WhenTitleIsEmpty_ShouldThrowException()
        {
            var item = new CreateTaskModel()
            {
                Title = "",
                Description = "Test Description",
            };

            var taskRepositoryMock = new Mock<ITaskRepository>();

            var taskService = new TaskService(taskRepositoryMock.Object);

            await Assert.ThrowsExceptionAsync<DomainValidationException>(() => taskService.CreateTask(item));
        }

        [DataTestMethod]
        [DataRow(0, false)]
        [DataRow(3, false)]
        public async Task UpdateTask_WhenInvalidStatus_ShouldThrowException(int status, bool valid)
        {
            var item = new UpdateTaskModel()
            {
                Title = "Test Title",
                Description = "Test Description",
                Status = status
            };
            Guid taskId = Guid.NewGuid();

            var taskRepositoryMock = new Mock<ITaskRepository>();

            var taskService = new TaskService(taskRepositoryMock.Object);

            await Assert.ThrowsExceptionAsync<DomainValidationException>(() => taskService.UpdateTask(taskId, item));
        }

        [TestMethod]
        public async Task UpdateTask_WhenTaskDoesNotExists_ShouldThrowException()
        {
            var item = new UpdateTaskModel()
            {
                Title = "Test Title",
                Description = "Test Description",
                Status = 2
            };

            Guid taskId = Guid.NewGuid();

            var taskRepositoryMock = new Mock<ITaskRepository>();
            taskRepositoryMock.Setup(x => x.GetById(taskId)).ReturnsAsync(() => null);

            var taskService = new TaskService(taskRepositoryMock.Object);

            await Assert.ThrowsExceptionAsync<EntityNotFoundException>(() => taskService.UpdateTask(taskId, item));
        }

        [DataTestMethod]
        [DataRow(0, false)]
        [DataRow(1, true)]
        [DataRow(2, true)]
        [DataRow(3, false)]
        public async Task GetFilteredTasks_ShouldValidatePassedStatus(int status, bool valid)
        {

            var taskRepositoryMock = new Mock<ITaskRepository>();

            var taskService = new TaskService(taskRepositoryMock.Object);

            if (!valid)
            {
                await Assert.ThrowsExceptionAsync<DomainValidationException>(() => taskService.GetFilteredTasks(status));
            }
            else
            {
                await taskService.GetFilteredTasks(status);
            }
        }

        [TestMethod]
        public async Task GetTaskById_WhenTaskDoesNotExists_ShouldThrowException()
        {
            var item = new UpdateTaskModel()
            {
                Title = "Test Title",
                Description = "Test Description",
                Status = 2
            };

            Guid taskId = Guid.NewGuid();

            var taskRepositoryMock = new Mock<ITaskRepository>();
            taskRepositoryMock.Setup(x => x.GetById(taskId)).ReturnsAsync(() => null);

            var taskService = new TaskService(taskRepositoryMock.Object);

            await Assert.ThrowsExceptionAsync<EntityNotFoundException>(() => taskService.GetTaskById(taskId));
        }
    }
}
