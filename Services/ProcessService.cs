using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TaskManagerApp.Models;
using TaskManagerApp.Repositories;
using TaskManagerApp.Resources;

namespace TaskManagerApp.Services
{
    public class ProcessService
    {
        private readonly IProcessRepository _repository;
        private readonly User _currentUser;

        public ProcessService(IProcessRepository repository, User currentUser)
        {
            _repository = repository;
            _currentUser = currentUser;
        }

        public async Task<(bool success, string error)> AddProcessAsync(string name)
        {
            if (_currentUser.Role != "Admin")
                return (false, Strings.MainWindow_AdminOnlyAddProcesses);

            if (string.IsNullOrWhiteSpace(name))
                return (false, Strings.MainWindow_ProcessNameCannotBeEmpty);

            try
            {
                var process = new Process
                {
                    Name = name,
                    OwnerUserId = _currentUser.Id,
                    CreatedAt = DateTime.Now,
                    Status = "Active"
                };

                await _repository.AddAsync(process);
                return (true, null);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(Strings.ProcessAddError + $": {ex.Message}");
                return (false, Strings.MainWindow_SaveFailed);
            }
        }

        public async Task<(bool success, string error)> UpdateProcessAsync(int id, string newName)
        {
            if (_currentUser.Role != "Admin")
                return (false, Strings.MainWindow_AdminOnlyEditProcesses);

            if (string.IsNullOrWhiteSpace(newName))
                return (false, Strings.MainWindow_ProcessNameCannotBeEmpty);

            try
            {
                var process = await _repository.GetByIdAsync(id);
                if (process == null)
                    return (false, Strings.MainWindow_ProcessNotFound);

                process.Name = newName;
                process.UpdatedAt = DateTime.UtcNow;

                await _repository.UpdateAsync(process);
                return (true, null);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(Strings.ProcessUpdateError + $": {ex.Message}");
                return (false, Strings.MainWindow_SaveFailed);
            }
        }

        public async Task<(bool success, string error)> DeleteProcessAsync(int id)
        {
            if (_currentUser.Role != "Admin")
                return (false, Strings.MainWindow_AdminOnlyEditProcesses);

            try
            {
                var process = await _repository.GetByIdAsync(id);
                if (process == null)
                    return (false, Strings.MainWindow_ProcessNotFound);

                await _repository.DeleteAsync(process);
                return (true, null);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(Strings.ProcessDeleteError + $": {ex.Message}");
                return (false, Strings.MainWindow_DeleteFailed);
            }
        }

        public async Task<List<Process>> GetAllProcessesAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<List<Process>> GetAllProcessesWithTasksAsync()
        {
            return await _repository.GetAllWithTasksAsync();
        }

        public async Task<Process> GetProcessByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }
    }
}