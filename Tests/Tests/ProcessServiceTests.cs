using Xunit;
using Moq;
using TaskManagerApp.Services;
using TaskManagerApp.Repositories;
using TaskManagerApp.Models;

namespace Tests
{
    public class ProcessServiceTests
    {

        [Fact]
        public async Task AddProcessAsync_NonAdminUser_ReturnsPermissionError()
        {
            var mockRepo = new Mock<IProcessRepository>();
            var currentUser = new User { Id = 1, Role = "Worker" };
            var service = new ProcessService(mockRepo.Object, currentUser);

            var (success, error) = await service.AddProcessAsync("Test Process");

            Assert.False(success);
            Assert.Contains("admin", error.ToLower());
            mockRepo.Verify(repo => repo.AddAsync(It.IsAny<Process>()), Times.Never);
        }

        [Fact]
        public async Task AddProcessAsync_AdminUser_Succeeds()
        {
            var mockRepo = new Mock<IProcessRepository>();
            mockRepo.Setup(repo => repo.AddAsync(It.IsAny<Process>()))
                .Returns(Task.CompletedTask)
                .Verifiable();

            var currentUser = new User { Id = 1, Role = "Admin" };
            var service = new ProcessService(mockRepo.Object, currentUser);

            var (success, error) = await service.AddProcessAsync("Test Process");

            Assert.True(success);
            Assert.Null(error);
            mockRepo.Verify(repo => repo.AddAsync(It.IsAny<Process>()), Times.Once);
        }

        [Fact]
        public async Task UpdateProcessAsync_NonAdminUser_ReturnsPermissionError()
        {
            var mockRepo = new Mock<IProcessRepository>();
            var currentUser = new User { Id = 1, Role = "Manager" };
            var service = new ProcessService(mockRepo.Object, currentUser);

            var (success, error) = await service.UpdateProcessAsync(1, "New Name");

            Assert.False(success);
            Assert.Contains("admin", error.ToLower());
        }

        [Fact]
        public async Task DeleteProcessAsync_WorkerUser_ReturnsPermissionError()
        {
            var mockRepo = new Mock<IProcessRepository>();
            var currentUser = new User { Id = 1, Role = "Worker" };
            var service = new ProcessService(mockRepo.Object, currentUser);

            var (success, error) = await service.DeleteProcessAsync(1);

            Assert.False(success);
            Assert.Contains("admin", error.ToLower());
        }



        [Fact]
        public async Task AddProcessAsync_EmptyName_ReturnsValidationError()
        {
            var mockRepo = new Mock<IProcessRepository>();
            var currentUser = new User { Id = 1, Role = "Admin" };
            var service = new ProcessService(mockRepo.Object, currentUser);

            var (success, error) = await service.AddProcessAsync("");

            Assert.False(success);
            Assert.Contains("empty", error.ToLower());
            mockRepo.Verify(repo => repo.AddAsync(It.IsAny<Process>()), Times.Never);
        }


        [Fact]
        public async Task GetAllProcessesAsync_ReturnsAllProcesses()
        {
            var mockRepo = new Mock<IProcessRepository>();
            mockRepo.Setup(repo => repo.GetAllAsync())
                .ReturnsAsync(new List<Process>
                {
                    new Process { Id = 1, Name = "Process 1" },
                    new Process { Id = 2, Name = "Process 2" }
                });

            var currentUser = new User { Id = 1, Role = "Admin" };
            var service = new ProcessService(mockRepo.Object, currentUser);

            var processes = await service.GetAllProcessesAsync();

            Assert.Equal(2, processes.Count);
            Assert.Contains(processes, p => p.Name == "Process 1");
            Assert.Contains(processes, p => p.Name == "Process 2");
        }

        [Fact]
        public async Task GetAllProcessesWithTasksAsync_ReturnsProcessesWithTasks()
        {
            var mockRepo = new Mock<IProcessRepository>();
            mockRepo.Setup(repo => repo.GetAllWithTasksAsync())
                .ReturnsAsync(new List<Process>
                {
                    new Process { Id = 1, Name = "Process 1", Tasks = new List<TaskItem> { new TaskItem { Id = 1 } } },
                    new Process { Id = 2, Name = "Process 2", Tasks = new List<TaskItem> { new TaskItem { Id = 2 } } }
                });

            var currentUser = new User { Id = 1, Role = "Admin" };
            var service = new ProcessService(mockRepo.Object, currentUser);

            var processes = await service.GetAllProcessesWithTasksAsync();

            Assert.Equal(2, processes.Count);
            Assert.All(processes, p => Assert.NotNull(p.Tasks));
        }


        [Fact]
        public async Task DeleteProcessAsync_AdminUser_Succeeds()
        {
            var mockRepo = new Mock<IProcessRepository>();
            mockRepo.Setup(repo => repo.GetByIdAsync(1))
                .ReturnsAsync(new Process { Id = 1, Name = "Test" });
            mockRepo.Setup(repo => repo.DeleteAsync(It.IsAny<Process>()))
                .Returns(Task.CompletedTask)
                .Verifiable();

            var currentUser = new User { Id = 1, Role = "Admin" };
            var service = new ProcessService(mockRepo.Object, currentUser);

            var (success, error) = await service.DeleteProcessAsync(1);

            Assert.True(success);
            Assert.Null(error);
            mockRepo.Verify(repo => repo.DeleteAsync(It.IsAny<Process>()), Times.Once);
        }

        [Fact]
        public async Task DeleteProcessAsync_ProcessNotFound_ReturnsError()
        {
            var mockRepo = new Mock<IProcessRepository>();
            mockRepo.Setup(repo => repo.GetByIdAsync(999))
                .ReturnsAsync((Process)null);

            var currentUser = new User { Id = 1, Role = "Admin" };
            var service = new ProcessService(mockRepo.Object, currentUser);

            var (success, error) = await service.DeleteProcessAsync(999);

            Assert.False(success);
            Assert.Contains("not found", error.ToLower());
        }

    }
}