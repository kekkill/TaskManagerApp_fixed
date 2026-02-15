using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TaskManagerApp.Data;
using TaskManagerApp.Models;
using TaskManagerApp.Repositories;
using TaskManagerApp.Services;

namespace Tests;

public abstract class TestBase : IDisposable
{
    protected IServiceProvider ServiceProvider;
    protected IServiceCollection Services;
    protected readonly IDbContextFactory ContextFactory;
    private bool _disposed = false;
    private readonly DbContextOptions<AppDbContext> _dbOptions;

    protected TestBase()
    {
        Services = new ServiceCollection();

        var databaseName = $"TestDB_{Guid.NewGuid()}";
        _dbOptions = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName)
            .Options;

        Services.AddSingleton<IDbContextFactory>(sp => new DbContextFactoryForTests(_dbOptions));
        Services.AddTransient<ITaskRepository, EfTaskRepository>();
        Services.AddTransient<IProcessRepository, EfProcessRepository>();
        Services.AddTransient<AuthService>();
        Services.AddTransient<TaskService>();
        Services.AddTransient<ProcessService>();

        ServiceProvider = Services.BuildServiceProvider();
        ContextFactory = ServiceProvider.GetRequiredService<IDbContextFactory>();
    }

    protected void SetupUserInDI(User user)
    {
        Services.AddSingleton(user);
        ServiceProvider = Services.BuildServiceProvider();
    }

    protected async Task<User> CreateAndSetupUserAsync(string username, string role = "Worker")
    {
        using var context = ContextFactory.CreateContext();
        var user = new User
        {
            Id = username.GetHashCode(),
            Username = username,
            Email = $"{username}@test.com",
            PasswordHash = "AQIDBAUGBwgJCgsMDQ4PEBESEw==",
            Role = role,
            CreatedAt = DateTime.Now
        };
        context.Users.Add(user);
        await context.SaveChangesAsync();

        SetupUserInDI(user);
        return user;
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        (ServiceProvider as IDisposable)?.Dispose();
    }
}

public class DbContextFactoryForTests : IDbContextFactory
{
    private readonly DbContextOptions<AppDbContext> _options;
    public DbContextFactoryForTests(DbContextOptions<AppDbContext> options) => _options = options;
    public AppDbContext CreateContext() => new AppDbContext(_options);
    public void Dispose() { }
}