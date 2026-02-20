using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TaskManagerApp.Models;
using TaskManagerApp.Repositories;
using TaskManagerApp.Resources;

namespace TaskManagerApp.Services;

public class TaskService
{
    private readonly ITaskRepository _repository;
    private readonly IUserSession _session;

    public TaskService(ITaskRepository repository, IUserSession session)
    {
        _repository = repository;
        _session = session;
    }

    private User CurrentUser =>
        _session.CurrentUser ?? throw new InvalidOperationException("User is not authenticated.");

    public (bool canEdit, string error) CanEditTask(TaskItem task)
    {
        if (CurrentUser.Role == "Admin" || CurrentUser.Role == "Manager")
            return (true, null);

        if (CurrentUser.Role == "Worker" && task.AssignedToUserId == CurrentUser.Id)
            return (true, null);

        return (false, Strings.MainWindow_WorkerCanEditOnlyOwnTasks);
    }

    public (bool canDelete, string error) CanDeleteTask(TaskItem task)
    {
        if (CurrentUser.Role == "Admin" || CurrentUser.Role == "Manager")
            return (true, null);

        if (CurrentUser.Role == "Worker" && task.AssignedToUserId == CurrentUser.Id)
            return (true, null);

        return (false, Strings.MainWindow_WorkerCanDeleteOnlyOwnTasks);
    }

    public async Task<(bool success, string error)> AddTaskAsync(string taskName, int processId, int? assignedToUserId)
    {
        if (string.IsNullOrWhiteSpace(taskName))
            return (false, Strings.MainWindow_TaskNameCannotBeEmpty);

        if (CurrentUser.Role == "Worker" && assignedToUserId.HasValue && assignedToUserId != CurrentUser.Id)
            return (false, Strings.MainWindow_WorkerCanEditOnlyOwnTasks);

        try
        {
            var task = new TaskItem
            {
                TaskName = taskName,
                ProcessId = processId,
                AssignedToUserId = assignedToUserId ?? CurrentUser.Id,
                Status = "Pending",
                CreatedAt = DateTime.Now
            };

            await _repository.AddAsync(task);
            return (true, null);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(Strings.TaskAddError + $" {ex.Message}");
            return (false, Strings.MainWindow_SaveFailed);
        }
    }

    public async Task<(bool success, string error)> UpdateTaskAsync(TaskItem task)
    {
        if (string.IsNullOrWhiteSpace(task.TaskName))
            return (false, Strings.MainWindow_TaskNameCannotBeEmpty);

        var (canEdit, error) = CanEditTask(task);
        if (!canEdit)
            return (false, error);

        try
        {
            await _repository.UpdateAsync(task);
            return (true, null);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(Strings.TaskUpdateError + $" {ex.Message}");
            return (false, Strings.MainWindow_SaveFailed);
        }
    }

    public async Task<(bool success, string error)> DeleteTaskAsync(int taskId)
    {
        try
        {
            var task = await _repository.GetByIdAsync(taskId);
            if (task == null)
                return (false, Strings.MainWindow_TaskNotFound);

            var (canDelete, error) = CanDeleteTask(task);
            if (!canDelete)
                return (false, error);

            await _repository.DeleteAsync(task);
            return (true, null);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(Strings.TaskDeleteError + $" {ex.Message}");
            return (false, Strings.MainWindow_DeleteFailed);
        }
    }

    public async Task<List<TaskItem>> GetTasksForProcessAsync(int processId)
    {
        var tasks = await _repository.GetByProcessIdAsync(processId);

        if (CurrentUser.Role == "Worker")
            tasks = tasks.Where(t => t.AssignedToUserId == CurrentUser.Id).ToList();

        return tasks;
    }

    public async Task<List<User>> GetWorkersAsync()
    {
        return await _repository.GetWorkersAsync();
    }
}