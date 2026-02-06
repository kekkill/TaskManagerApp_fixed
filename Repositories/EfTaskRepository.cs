using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TaskManagerApp.Data;
using TaskManagerApp.Models;

namespace TaskManagerApp.Repositories
{
    public class EfTaskRepository : ITaskRepository
    {
        private readonly IDbContextFactory _contextFactory;

        public EfTaskRepository(IDbContextFactory contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task AddAsync(TaskItem task)
        {
            using (var context = _contextFactory.CreateContext())
            {
                context.Tasks.Add(task);
                await context.SaveChangesAsync();
            }
        }

        public async Task UpdateAsync(TaskItem task)
        {
            using (var context = _contextFactory.CreateContext())
            {
                context.Tasks.Update(task);
                await context.SaveChangesAsync();
            }
        }

        public async Task DeleteAsync(TaskItem task)
        {
            using (var context = _contextFactory.CreateContext())
            {
                context.Tasks.Remove(task);
                await context.SaveChangesAsync();
            }
        }

        public async Task<List<TaskItem>> GetByProcessIdAsync(int processId)
        {
            using (var context = _contextFactory.CreateContext())
            {
                return await context.Tasks
                    .Include(t => t.AssignedToUser)
                    .Where(t => t.ProcessId == processId)
                    .ToListAsync();
            }
        }

        public async Task<TaskItem> GetByIdAsync(int id)
        {
            using (var context = _contextFactory.CreateContext())
            {
                return await context.Tasks.FindAsync(id);
            }
        }

        public async Task<List<User>> GetWorkersAsync()
        {
            using (var context = _contextFactory.CreateContext())
            {
                return await context.Users
                    .Where(u => u.Role == "Worker")
                    .OrderBy(u => u.Username)
                    .ToListAsync();
            }
        }
    }
}