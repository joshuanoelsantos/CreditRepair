using Finstro.Core.Dtos;
using Finstro.Core.Interfaces;
using Finstro.Core.Models;
using Moq;

namespace Finstro.Core.UnitTests
{
    [TestClass]
    public sealed class TaskServiceTests
    {
        [TestMethod]
        public async Task WhenCreateTask_ShouldSaveCorrectData()
        {
            var item = new CreateTaskDto()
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
        public async Task WhenUpdateTask_ShouldSaveCorrectData()
        {
            var item = new UpdateTaskDto()
            {
                Title = "Test Title",
                Description = "Test Description",
                Status = Enums.TaskStatus.Done
            };

            Guid taskId = Guid.NewGuid();

            var taskRepositoryMock = new Mock<ITaskRepository>();
            taskRepositoryMock.Setup(x => x.GetById(taskId)).ReturnsAsync(new TaskItem() { Id = taskId });

            var taskService = new TaskService(taskRepositoryMock.Object);

            var task = await taskService.UpdateTask(taskId, item);

            Assert.IsNotNull(task);
            Assert.AreEqual(item.Title, task.Title);
            Assert.AreEqual(item.Description, task.Description);
            Assert.AreEqual(item.Status, task.Status);

            Assert.AreEqual(taskId, task.Id);

            taskRepositoryMock.Verify(x => x.GetById(taskId));
            taskRepositoryMock.Verify(r => r.Update(
                It.Is<TaskItem>(t => t.Title == item.Title && t.Description == item.Description)
            ), Times.Once);

        }
    }
}
