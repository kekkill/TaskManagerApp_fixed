using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using TaskManagerApp.Models;
using TaskManagerApp.Resources;
using TaskManagerApp.Services;
using TaskManagerApp.ViewModels;

namespace TaskManagerApp.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly TaskService _taskService;
        private readonly ProcessService _processService;
        private readonly User _currentUser;
        private readonly IDialogService _dialogService;

        private bool _isInitializing = true;

        public ObservableCollection<Process> Processes { get; }
        public ObservableCollection<TaskItem> Tasks { get; }
        public ObservableCollection<Process> ProcessComboBoxItems { get; }

        private Process _selectedProcess;
        public Process SelectedProcess
        {
            get => _selectedProcess;
            set
            {
                if (_isInitializing && value == null)
                    return;

                if (_selectedProcess != value)
                {
                    _selectedProcess = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(IsAddTaskEnabled));
                    OnPropertyChanged(nameof(IsEditTaskEnabled));
                    _ = LoadTasksForProcessAsync();
                }
            }
        }

        private TaskItem _selectedTask;
        public TaskItem SelectedTask
        {
            get => _selectedTask;
            set
            {
                if (_isInitializing && value == null)
                    return;

                _selectedTask = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsEditTaskEnabled));
            }
        }

        private string _totalTasksText = "0";
        public string TotalTasksText
        {
            get => _totalTasksText;
            private set { _totalTasksText = value; OnPropertyChanged(); }
        }

        public bool IsAddTaskEnabled => SelectedProcess != null;
        public bool IsEditTaskEnabled => SelectedTask != null;
        public bool CanEditProcesses => _currentUser.Role == "Admin";
        public Visibility EditProcessButtonVisibility =>
            _currentUser.Role == "Admin" ? Visibility.Visible : Visibility.Collapsed;

        public ICommand RefreshCommand { get; }
        public ICommand AddTaskCommand { get; }
        public ICommand AddProcessCommand { get; }
        public ICommand EditProcessCommand { get; }
        public ICommand EditTaskCommand { get; }
        public ICommand DeleteProcessCommand { get; }
        public ICommand DeleteTaskCommand { get; }

        public MainViewModel(
            TaskService taskService,
            ProcessService processService,
            User currentUser,
            IDialogService dialogService)
        {
            _taskService = taskService;
            _processService = processService;
            _currentUser = currentUser;
            _dialogService = dialogService;

            Processes = new ObservableCollection<Process>();
            Tasks = new ObservableCollection<TaskItem>();
            ProcessComboBoxItems = new ObservableCollection<Process>();

            RefreshCommand = new AsyncRelayCommand(RefreshDataAsync);
            AddTaskCommand = new AsyncRelayCommand(AddTaskAsync);
            AddProcessCommand = new AsyncRelayCommand(AddProcessAsync);
            EditProcessCommand = new AsyncRelayCommand(EditProcessAsync);
            EditTaskCommand = new AsyncRelayCommand(EditTaskAsync);
            DeleteProcessCommand = new AsyncRelayCommand<object>(DeleteProcessAsync);
            DeleteTaskCommand = new AsyncRelayCommand<object>(DeleteTaskAsync);

            _ = LoadProcessesAsync();
            _ = LoadProcessesComboBoxAsync();
        }

        private async Task LoadProcessesAsync()
        {
            try
            {
                var processes = await _processService.GetAllProcessesWithTasksAsync();
                Processes.Clear();
                foreach (var p in processes) Processes.Add(p);

                if (Processes.Any())
                {
                    await Task.Delay(50);

                    SelectedProcess = Processes.First();

                    _isInitializing = false;
                }
                else
                {
                    Tasks.Clear();
                    _isInitializing = false; 
                }
            }
            catch (Exception ex)
            {
                _dialogService.ShowMessageBox(ex.Message, Strings.MainWindow_ErrorTitle, MessageBoxButton.OK, MessageBoxImage.Error);
                _isInitializing = false; 
            }
        }

        private async Task LoadProcessesComboBoxAsync()
        {
            try
            {
                var processes = await _processService.GetAllProcessesAsync();
                ProcessComboBoxItems.Clear();
                foreach (var p in processes) ProcessComboBoxItems.Add(p);
            }
            catch (Exception ex)
            {
                _dialogService.ShowMessageBox(ex.Message, Strings.MainWindow_ErrorTitle, MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task LoadTasksForProcessAsync()
        {
            if (SelectedProcess == null) return;

            try
            {
                var tasks = await _taskService.GetTasksForProcessAsync(SelectedProcess.Id);
                Tasks.Clear();
                foreach (var t in tasks) Tasks.Add(t);

                TotalTasksText = _currentUser.Role == "Worker"
                    ? string.Format(Strings.MainWindow_YourTasksCount, tasks.Count)
                    : tasks.Count.ToString();

                if (tasks.Any() && SelectedTask == null && !_isInitializing)
                {
                    await Task.Delay(30);
                    SelectedTask = Tasks.First();
                }
            }
            catch (Exception ex)
            {
                _dialogService.ShowMessageBox(ex.Message, Strings.MainWindow_ErrorTitle, MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task RefreshDataAsync()
        {
            await LoadProcessesAsync();
            await LoadProcessesComboBoxAsync();
            _dialogService.ShowMessageBox(Strings.MainWindow_DataUpdated, Strings.MainWindow_SuccessTitle, MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private async Task AddTaskAsync()
        {
            if (SelectedProcess == null)
            {
                _dialogService.ShowMessageBox(Strings.MainWindow_SelectProcessFirst, Strings.MainWindow_WarningTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                List<User> workers = null;
                if (_currentUser.Role == "Admin" || _currentUser.Role == "Manager")
                {
                    workers = await _taskService.GetWorkersAsync();
                }

                if (_dialogService.ShowInputDialog(
                    Strings.MainWindow_AddTaskTitle,
                    Strings.MainWindow_AddTaskLabel,
                    workers,
                    out string taskName,
                    out int? selectedWorkerId))
                {
                    var (success, error) = await _taskService.AddTaskAsync(taskName, SelectedProcess.Id, selectedWorkerId);
                    if (success)
                    {
                        await LoadTasksForProcessAsync();
                        _dialogService.ShowMessageBox(
                            string.Format(Strings.MainWindow_TaskAddedSuccess, taskName),
                            Strings.MainWindow_SuccessTitle,
                            MessageBoxButton.OK,
                            MessageBoxImage.Information);
                    }
                    else
                    {
                        _dialogService.ShowMessageBox(error ?? Strings.MainWindow_ErrorTitle, Strings.MainWindow_WarningTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                _dialogService.ShowMessageBox(Strings.ErrorMessage + $" {ex.Message}", Strings.MainWindow_ErrorTitle, MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task AddProcessAsync()
        {
            if (_currentUser.Role != "Admin")
            {
                _dialogService.ShowMessageBox(Strings.MainWindow_AdminOnlyAddProcesses, Strings.MainWindow_WarningTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (_dialogService.ShowInputDialog(
                Strings.MainWindow_AddProcessTitle,
                Strings.MainWindow_AddProcessLabel,
                null,
                out string processName,
                out _))
            {
                if (string.IsNullOrWhiteSpace(processName))
                {
                    _dialogService.ShowMessageBox(Strings.MainWindow_ProcessNameCannotBeEmpty, Strings.MainWindow_WarningTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var (success, error) = await _processService.AddProcessAsync(processName);
                if (success)
                {
                    await LoadProcessesAsync();
                    await LoadProcessesComboBoxAsync();
                    _dialogService.ShowMessageBox(
                        string.Format(Strings.MainWindow_ProcessAddedSuccess, processName),
                        Strings.MainWindow_SuccessTitle,
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }
                else
                {
                    _dialogService.ShowMessageBox(error ?? Strings.MainWindow_SaveFailed, Strings.MainWindow_WarningTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }

        private async Task EditProcessAsync()
        {
            if (_currentUser.Role != "Admin" || SelectedProcess == null) return;

            if (_dialogService.ShowInputDialog(
                Strings.MainWindow_EditProcessTitle,
                Strings.MainWindow_EditProcessLabel,
                null,
                out string newName,
                out _))
            {
                if (string.IsNullOrWhiteSpace(newName))
                {
                    _dialogService.ShowMessageBox(Strings.MainWindow_ProcessNameCannotBeEmpty, Strings.MainWindow_WarningTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var (success, error) = await _processService.UpdateProcessAsync(SelectedProcess.Id, newName);
                if (success)
                {
                    await LoadProcessesAsync();
                    await LoadProcessesComboBoxAsync();
                    _dialogService.ShowMessageBox(Strings.MainWindow_ProcessUpdatedSuccess, Strings.MainWindow_SuccessTitle, MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    _dialogService.ShowMessageBox(error ?? Strings.MainWindow_SaveFailed, Strings.MainWindow_WarningTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }

        private async Task EditTaskAsync()
        {
            if (SelectedTask == null) return;

            var (canEdit, error) = _taskService.CanEditTask(SelectedTask);
            if (!canEdit)
            {
                _dialogService.ShowMessageBox(error ?? Strings.MainWindow_WorkerCanEditOnlyOwnTasks, Strings.MainWindow_WarningTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var workers = (_currentUser.Role == "Admin" || _currentUser.Role == "Manager")
                    ? await _taskService.GetWorkersAsync()
                    : null;

                if (_dialogService.ShowInputDialog(
                    Strings.MainWindow_EditTaskTitle,
                    Strings.MainWindow_EditTaskLabel,
                    workers,
                    out string newName,
                    out int? selectedWorkerId))
                {
                    if (string.IsNullOrWhiteSpace(newName))
                    {
                        _dialogService.ShowMessageBox(Strings.MainWindow_TaskNameCannotBeEmpty, Strings.MainWindow_WarningTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    var taskId = SelectedTask.Id;

                    var updatedTask = new TaskItem
                    {
                        Id = SelectedTask.Id,
                        TaskName = newName,
                        ProcessId = SelectedTask.ProcessId,
                        AssignedToUserId = selectedWorkerId ?? SelectedTask.AssignedToUserId,
                        Status = SelectedTask.Status,
                        Priority = SelectedTask.Priority,
                        Description = SelectedTask.Description,
                        CreatedAt = SelectedTask.CreatedAt,
                        DueDate = SelectedTask.DueDate,
                        CompletedAt = SelectedTask.CompletedAt
                    };

                    var (success, updateError) = await _taskService.UpdateTaskAsync(updatedTask);
                    if (success)
                    {
                        await LoadTasksForProcessAsync();

                        var refreshedTask = Tasks.FirstOrDefault(t => t.Id == taskId);
                        if (refreshedTask != null)
                        {
                            SelectedTask = refreshedTask;
                        }

                        _dialogService.ShowMessageBox(Strings.MainWindow_TaskUpdatedSuccess, Strings.MainWindow_SuccessTitle, MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        _dialogService.ShowMessageBox(updateError ?? Strings.MainWindow_SaveFailed, Strings.MainWindow_ErrorTitle, MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                _dialogService.ShowMessageBox(Strings.ErrorMessage + $" {ex.Message}", Strings.MainWindow_ErrorTitle, MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task DeleteProcessAsync(object parameter)
        {
            if (_currentUser.Role != "Admin") return;

            var processId = parameter as int?;
            if (!processId.HasValue) return;

            var process = await _processService.GetProcessByIdAsync(processId.Value);
            if (process == null) return;

            var result = _dialogService.ShowMessageBox(
                string.Format(Strings.MainWindow_DeleteProcessConfirmation, process.Name),
                Strings.MainWindow_ConfirmationTitle,
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                var (success, error) = await _processService.DeleteProcessAsync(processId.Value);
                if (success)
                {
                    await LoadProcessesAsync();
                    await LoadProcessesComboBoxAsync();
                    _dialogService.ShowMessageBox(Strings.MainWindow_ProcessDeletedSuccess, Strings.MainWindow_SuccessTitle, MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    _dialogService.ShowMessageBox(error ?? Strings.MainWindow_DeleteFailed, Strings.MainWindow_WarningTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }

        private async Task DeleteTaskAsync(object parameter)
        {
            var taskId = parameter as int?;
            if (!taskId.HasValue) return;

            var task = await FindTaskByIdAsync(taskId.Value);
            if (task == null)
            {
                _dialogService.ShowMessageBox(Strings.MainWindow_TaskNotFound, Strings.MainWindow_WarningTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var (canDelete, error) = _taskService.CanDeleteTask(task);
            if (!canDelete)
            {
                _dialogService.ShowMessageBox(error ?? Strings.MainWindow_WorkerCanDeleteOnlyOwnTasks, Strings.MainWindow_WarningTitle, MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = _dialogService.ShowMessageBox(
                string.Format(Strings.MainWindow_DeleteTaskConfirmation, task.TaskName),
                Strings.MainWindow_ConfirmationTitle,
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                var (success, deleteError) = await _taskService.DeleteTaskAsync(task.Id);
                if (success)
                {
                    await LoadTasksForProcessAsync();
                    _dialogService.ShowMessageBox(Strings.MainWindow_TaskDeletedSuccess, Strings.MainWindow_SuccessTitle, MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    _dialogService.ShowMessageBox(deleteError ?? Strings.MainWindow_DeleteFailed, Strings.MainWindow_ErrorTitle, MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private async Task<TaskItem> FindTaskByIdAsync(int taskId)
        {
            var task = (await _taskService.GetTasksForProcessAsync(0))
                .FirstOrDefault(t => t.Id == taskId);
            if (task != null) return task;

            var processes = await _processService.GetAllProcessesAsync();
            foreach (var process in processes)
            {
                task = (await _taskService.GetTasksForProcessAsync(process.Id))
                    .FirstOrDefault(t => t.Id == taskId);
                if (task != null) return task;
            }
            return null;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}