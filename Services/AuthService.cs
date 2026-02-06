using Microsoft.EntityFrameworkCore;
using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using TaskManagerApp.Data;
using TaskManagerApp.Models;

namespace TaskManagerApp.Services
{
    public class AuthService
    {
        private readonly IDbContextFactory _contextFactory;

        public AuthService(IDbContextFactory contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<User> AuthenticateAsync(string username, string password)
        {
            using (var context = _contextFactory.CreateContext())
            {
                var user = await context.Users.FirstOrDefaultAsync(u => u.Username == username);
                if (user != null && VerifyPassword(password, user.PasswordHash))
                {
                    return user;
                }
                return null;
            }
        }

        public async Task<bool> RegisterUserAsync(string username, string password, string email)
        {
            using (var context = _contextFactory.CreateContext())
            {
                if (await context.Users.AnyAsync(u => u.Username == username || u.Email == email))
                {
                    return false;
                }

                var user = new User
                {
                    Username = username,
                    Email = email,
                    PasswordHash = HashPassword(password),
                    Role = "Worker",
                    CreatedAt = System.DateTime.Now
                };

                context.Users.Add(user);
                await context.SaveChangesAsync();
                return true;
            }
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }

        private bool VerifyPassword(string password, string storedHash)
        {
            return HashPassword(password) == storedHash;
        }
    }
}