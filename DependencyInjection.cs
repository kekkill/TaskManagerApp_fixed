using Microsoft.Extensions.DependencyInjection;
using System;
using TaskManagerApp.Data;
using TaskManagerApp.Repositories;
using TaskManagerApp.Services;
using TaskManagerApp.ViewModels;

namespace TaskManagerApp;

public static class DependencyInjection
{
    private static IServiceProvider _serviceProvider;
    private static IServiceCollection _services;

    public static void Init()
    {
        _services = new ServiceCollection();

        _services.AddSingleton<IDbContextFactory>(sp =>
            new DbContextFactory(AppSettings.ConnectionString));

        _services.AddSingleton<IUserSession, UserSession>();

        _services.AddTransient<ITaskRepository, EfTaskRepository>();
        _services.AddTransient<IProcessRepository, EfProcessRepository>();

        _services.AddTransient<AuthService>();
        _services.AddTransient<TaskService>();
        _services.AddTransient<ProcessService>();

        _services.AddSingleton<IDialogService, DialogService>();

        _services.AddTransient<MainViewModel>();
        _services.AddTransient<MainWindow>();

        _serviceProvider = _services.BuildServiceProvider();
    }

    public static T GetService<T>() where T : class
    {
        if (_serviceProvider == null) Init();
        return _serviceProvider.GetRequiredService<T>();
    }
}