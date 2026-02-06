using System.Collections.Generic;
using System.Threading.Tasks;
using TaskManagerApp.Models;

namespace TaskManagerApp.Repositories
{
    public interface ITaskRepository
    {
        Task AddAsync(TaskItem task);
        Task UpdateAsync(TaskItem task);
        Task DeleteAsync(TaskItem task);
        Task<List<TaskItem>> GetByProcessIdAsync(int processId);
        Task<TaskItem> GetByIdAsync(int id);
        Task<List<User>> GetWorkersAsync();
    }
}