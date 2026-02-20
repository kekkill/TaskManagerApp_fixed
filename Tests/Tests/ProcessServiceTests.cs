using Microsoft.Extensions.DependencyInjection;
using TaskManagerApp.Models;
using TaskManagerApp.Resources;
using TaskManagerApp.Services;
using Xunit;

namespace Tests;

public class ProcessServiceTests : TestBase
{
    [Fact]
    public async Task AddProcessAsync_AdminUser_Succeeds()
    {
        await CreateAndSignInUserAsync("admin1", "Admin");
        var service = ServiceProvider.GetRequiredService<ProcessService>();

        var (success, error) = await service.AddProcessAsync("Test Process");

        Assert.True(success);
        Assert.Null(error);
    }

    [Fact]
    public async Task AddProcessAsync_NonAdminUser_ReturnsPermissionError()
    {
        await CreateAndSignInUserAsync("worker1", "Worker");
        var service = ServiceProvider.GetRequiredService<ProcessService>();

        var (success, error) = await service.AddProcessAsync("Test Process");

        Assert.False(success);
        Assert.Contains(Strings.MainWindow_AdminOnlyAddProcesses, error);
    }

    [Fact]
    public async Task UpdateProcessAsync_NonAdminUser_ReturnsPermissionError()
    {
        await CreateAndSignInUserAsync("manager1", "Manager");
        var service = ServiceProvider.GetRequiredService<ProcessService>();

        var (success, error) = await service.UpdateProcessAsync(1, "New Name");

        Assert.False(success);
        Assert.Contains(Strings.MainWindow_AdminOnlyEditProcesses, error);
    }

    [Fact]
    public async Task GetAllProcessesAsync_ReturnsAllProcesses()
    {
        await CreateAndSignInUserAsync("admin1", "Admin");
        var service = ServiceProvider.GetRequiredService<ProcessService>();

        using (var context = ContextFactory.CreateContext())
        {
            context.Processes.Add(new Process { Id = 1, Name = "Process 1" });
            context.Processes.Add(new Process { Id = 2, Name = "Process 2" });
            await context.SaveChangesAsync();
        }

        var processes = await service.GetAllProcessesAsync();
        Assert.Equal(2, processes.Count);
    }

    [Fact]
    public async Task DeleteProcessAsync_ProcessNotFound_ReturnsError()
    {
        await CreateAndSignInUserAsync("admin1", "Admin");
        var service = ServiceProvider.GetRequiredService<ProcessService>();

        var (success, error) = await service.DeleteProcessAsync(999);

        Assert.False(success);
        Assert.Contains(Strings.MainWindow_ProcessNotFound, error);
    }
}