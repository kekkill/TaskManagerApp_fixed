using Microsoft.Extensions.DependencyInjection;
using TaskManagerApp.Models;
using TaskManagerApp.Resources;
using TaskManagerApp.Services;
using Xunit;

namespace Tests;

public class TaskServiceTests : TestBase
{
    [Fact]
    public async Task AddTaskAsync_WithEmptyName_ReturnsValidationError()
    {
        await CreateAndSetupUserAsync("worker1", "Worker");
        var service = ServiceProvider.GetRequiredService<TaskService>();

        var (success, error) = await service.AddTaskAsync("", 1, null);

        Assert.False(success);
        Assert.Contains(Strings.MainWindow_TaskNameCannotBeEmpty, error);
    }

    [Fact]
    public async Task AddTaskAsync_WorkerAssigningToOtherUser_ReturnsPermissionError()
    {
        await CreateAndSetupUserAsync("worker1", "Worker");
        var service = ServiceProvider.GetRequiredService<TaskService>();  //Во всех тестах также использовал DI

        var (success, error) = await service.AddTaskAsync("Test task", 1, 999);

        Assert.False(success);
        Assert.Contains(Strings.MainWindow_WorkerCanEditOnlyOwnTasks, error);
    }

    [Fact]
    public async Task AddTaskAsync_AdminCanAssignToAnyUser_Succeeds()
    {
        await CreateAndSetupUserAsync("admin1", "Admin");
        var service = ServiceProvider.GetRequiredService<TaskService>();

        var (success, error) = await service.AddTaskAsync("Test task", 1, 999);

        Assert.True(success);
        Assert.Null(error);
    }

    [Fact]
    public async Task CanEditTask_WorkerEditingOwnTask_ReturnsTrue()
    {
        var currentUser = await CreateAndSetupUserAsync("worker1", "Worker");
        var service = ServiceProvider.GetRequiredService<TaskService>();

        var ownTask = new TaskItem { Id = 1, AssignedToUserId = currentUser.Id };

        var (canEdit, error) = service.CanEditTask(ownTask);

        Assert.True(canEdit);
        Assert.Null(error);
    }

    [Fact]
    public async Task CanEditTask_WorkerEditingOtherTask_ReturnsFalse()
    {
        await CreateAndSetupUserAsync("worker1", "Worker");
        var service = ServiceProvider.GetRequiredService<TaskService>();

        var otherTask = new TaskItem { Id = 2, AssignedToUserId = 999 };

        var (canEdit, error) = service.CanEditTask(otherTask);

        Assert.False(canEdit);
        Assert.Contains(Strings.MainWindow_WorkerCanEditOnlyOwnTasks, error);
    }

    [Fact]
    public async Task GetTasksForProcessAsync_WorkerSeesOnlyOwnTasks()
    {
        var currentUser = await CreateAndSetupUserAsync("worker1", "Worker");
        var service = ServiceProvider.GetRequiredService<TaskService>();

        using (var context = ContextFactory.CreateContext())
        {
            context.Tasks.Add(new TaskItem { Id = 1, ProcessId = 1, TaskName = "My task", AssignedToUserId = currentUser.Id });
            context.Tasks.Add(new TaskItem { Id = 2, ProcessId = 1, TaskName = "Other task", AssignedToUserId = 888 });
            await context.SaveChangesAsync();
        }

        var tasks = await service.GetTasksForProcessAsync(1);

        Assert.Single(tasks);
        Assert.All(tasks, t => Assert.Equal(currentUser.Id, t.AssignedToUserId));
    }

    [Fact]
    public async Task DeleteTaskAsync_AdminCanDeleteAnything_Succeeds()
    {
        await CreateAndSetupUserAsync("admin1", "Admin");
        var service = ServiceProvider.GetRequiredService<TaskService>();

        using (var context = ContextFactory.CreateContext())
        {
            context.Tasks.Add(new TaskItem { Id = 10, TaskName = "Admin Target", ProcessId = 1 });
            await context.SaveChangesAsync();
        }

        var (success, error) = await service.DeleteTaskAsync(10);

        Assert.True(success);
        Assert.Null(error);
    }
}