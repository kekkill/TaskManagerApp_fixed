using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TaskManagerApp.Models;
using TaskManagerApp.Repositories;
using TaskManagerApp.Resources;

namespace TaskManagerApp.Services
{
    public class TaskService
    {
        private readonly ITaskRepository _repository;
        private readonly User _currentUser;

        public TaskService(ITaskRepository repository, User currentUser)
        {
            _repository = repository;
            _currentUser = currentUser;
        }
        public (bool canEdit, string error) CanEditTask(TaskItem task)
        {
            if (_currentUser.Role == "Admin" || _currentUser.Role == "Manager")
                return (true, null);

            if (_currentUser.Role == "Worker" && task.AssignedToUserId == _currentUser.Id)
                return (true, null);

            return (false, Strings.MainWindow_WorkerCanEditOnlyOwnTasks);
        }

        public (bool canDelete, string error) CanDeleteTask(TaskItem task)
        {
            if (_currentUser.Role == "Admin" || _currentUser.Role == "Manager")
                return (true, null);

            if (_currentUser.Role == "Worker" && task.AssignedToUserId == _currentUser.Id)
                return (true, null);

            return (false, Strings.MainWindow_WorkerCanDeleteOnlyOwnTasks);
        }

        public async Task<(bool success, string error)> AddTaskAsync(string taskName, int processId, int? assignedToUserId)
        {
            if (string.IsNullOrWhiteSpace(taskName))
                return (false, Strings.MainWindow_TaskNameCannotBeEmpty);

            if (_currentUser.Role == "Worker" && assignedToUserId.HasValue && assignedToUserId != _currentUser.Id)
                return (false, Strings.MainWindow_WorkerCanEditOnlyOwnTasks);

            try
            {
                var task = new TaskItem
                {
                    TaskName = taskName,
                    ProcessId = processId,
                    AssignedToUserId = assignedToUserId ?? _currentUser.Id,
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
            return await _repository.GetByProcessIdAsync(processId);
        }

        public async Task<List<User>> GetWorkersAsync()
        {
            return await _repository.GetWorkersAsync();
        }
    }
}