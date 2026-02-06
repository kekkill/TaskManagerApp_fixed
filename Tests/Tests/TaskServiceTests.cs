using Xunit;
using Moq;
using TaskManagerApp.Services;
using TaskManagerApp.Repositories;
using TaskManagerApp.Models;
using TaskManagerApp.Resources;

namespace Tests
{
    public class TaskServiceTests
    {
        [Fact]
        public async Task AddTaskAsync_WithEmptyName_ReturnsValidationError()
        {
            var mockRepo = new Mock<ITaskRepository>();
            var currentUser = new User { Id = 1, Role = "Worker" };
            var service = new TaskService(mockRepo.Object, currentUser);

            var (success, error) = await service.AddTaskAsync("", 1, null); 

            Assert.False(success);
            Assert.Equal(Strings.MainWindow_TaskNameCannotBeEmpty, error);
            mockRepo.Verify(repo => repo.AddAsync(It.IsAny<TaskItem>()), Times.Never);
        }

        [Fact]
        public void CanEditTask_WorkerEditingOwnTask_ReturnsTrue()
        {
            var mockRepo = new Mock<ITaskRepository>();
            var currentUser = new User { Id = 1, Role = "Worker" };
            var service = new TaskService(mockRepo.Object, currentUser);

            var ownTask = new TaskItem { Id = 1, AssignedToUserId = 1 };

            var (canEdit, error) = service.CanEditTask(ownTask); 

            Assert.True(canEdit);
            Assert.Null(error);
        }

        [Fact]
        public async Task GetTasksForProcessAsync_WorkerSeesOnlyOwnTasks()
        {
            var mockRepo = new Mock<ITaskRepository>();
            mockRepo.Setup(repo => repo.GetByProcessIdAsync(1))
                .ReturnsAsync(new List<TaskItem> 
                {
                    new TaskItem { Id = 1, AssignedToUserId = 1, TaskName = "My task" },
                    new TaskItem { Id = 2, AssignedToUserId = 2, TaskName = "Other task" }
                });

            var currentUser = new User { Id = 1, Role = "Worker" };
            var service = new TaskService(mockRepo.Object, currentUser);

            var tasks = await service.GetTasksForProcessAsync(1); 

            Assert.Single(tasks);
            Assert.All(tasks, t => Assert.Equal(1, t.AssignedToUserId));
        }
    }
}