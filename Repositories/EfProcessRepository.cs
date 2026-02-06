using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TaskManagerApp.Data;
using TaskManagerApp.Models;

namespace TaskManagerApp.Repositories
{
    public class EfProcessRepository : IProcessRepository
    {
        private readonly IDbContextFactory _contextFactory;

        public EfProcessRepository(IDbContextFactory contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task AddAsync(Process process)
        {
            using (var context = _contextFactory.CreateContext())
            {
                context.Processes.Add(process);
                await context.SaveChangesAsync();
            }
        }

        public async Task UpdateAsync(Process process)
        {
            using (var context = _contextFactory.CreateContext())
            {
                context.Processes.Update(process);
                await context.SaveChangesAsync();
            }
        }

        public async Task DeleteAsync(Process process)
        {
            using (var context = _contextFactory.CreateContext())
            {
                context.Processes.Remove(process);
                await context.SaveChangesAsync();
            }
        }

        public async Task<List<Process>> GetAllAsync()
        {
            using (var context = _contextFactory.CreateContext())
            {
                return await context.Processes
                    .OrderBy(p => p.Name)
                    .ToListAsync();
            }
        }

        public async Task<List<Process>> GetAllWithTasksAsync()
        {
            using (var context = _contextFactory.CreateContext())
            {
                return await context.Processes
                    .Include(p => p.Tasks)
                        .ThenInclude(t => t.AssignedToUser)
                    .OrderBy(p => p.Name)
                    .ToListAsync();
            }
        }

        public async Task<Process> GetByIdAsync(int id)
        {
            using (var context = _contextFactory.CreateContext())
            {
                return await context.Processes.FindAsync(id);
            }
        }
    }
}