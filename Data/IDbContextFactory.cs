using Microsoft.EntityFrameworkCore;

namespace TaskManagerApp.Data
{
    public interface IDbContextFactory
    {
        AppDbContext CreateContext();
    }
}