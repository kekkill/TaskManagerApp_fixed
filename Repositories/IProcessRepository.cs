using System.Collections.Generic;
using System.Threading.Tasks;
using TaskManagerApp.Models;

namespace TaskManagerApp.Repositories
{
    public interface IProcessRepository
    {
        Task AddAsync(Process process);
        Task UpdateAsync(Process process);
        Task DeleteAsync(Process process);
        Task<List<Process>> GetAllAsync();
        Task<List<Process>> GetAllWithTasksAsync();
        Task<Process> GetByIdAsync(int id);
    }
}