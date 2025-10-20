using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Wybod.TaskTest.Controllers;
using Wybod.TaskTest.Data.Models;
using Wybod.TaskTest.Data.Repositories;

namespace Wybod.TaskTest.Tests.Controllers
{
    public class TasksControllerTests
    {
        private readonly Mock<ITaskRepository> _mockRepo;
        private readonly TasksController _controller;
        private readonly Mock<ILogger<TasksController>> _logger;

        public TasksControllerTests()
        {
            _mockRepo = new Mock<ITaskRepository>();
            _logger = new Mock<ILogger<TasksController>>();
            _controller = new TasksController(_mockRepo.Object, _logger.Object);
        }

        [Fact]
        public async Task GivenGetTasks_ThenReturn200WithTaskList()
        {
            // Arrange
            var tasks = new List<TaskItem> { new TaskItem { Title = "Test Task" } };
            _mockRepo.Setup(r => r.GetAll()).Returns(tasks);

            // Act
            var result = await _controller.GetTasks();
            var okResult = result.Result as OkObjectResult;

            // Assert
            Assert.NotNull(okResult);
            Assert.Equal(200, okResult!.StatusCode);
            Assert.Equal(tasks, okResult.Value);
        }

        [Fact]
        public async Task GivenGetTask_WhenTaskExists_ThenReturn200()
        {
            // Arrange
            var taskId = Guid.NewGuid();
            var task = new TaskItem { Id = taskId, Title = "Test" };
            _mockRepo.Setup(r => r.GetById(taskId)).Returns(task);

            // Act
            var result = await _controller.GetTask(taskId);
            var okResult = result.Result as OkObjectResult;

            // Assert
            Assert.NotNull(okResult);
            Assert.Equal(200, okResult!.StatusCode);
            Assert.Equal(task, okResult.Value);
        }

        [Fact]
        public async Task GetTask_WhenTaskDoesNotExist_ThenReturn404()
        {
            // Arrange
            _mockRepo.Setup(r => r.GetById(It.IsAny<Guid>())).Returns((TaskItem?)null);

            // Act
            var result = await _controller.GetTask(Guid.NewGuid());

            // Assert
            Assert.IsType<NotFoundObjectResult>(result.Result);
        }
    }
}
