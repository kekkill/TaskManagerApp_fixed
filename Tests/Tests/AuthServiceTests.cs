using Xunit;
using Moq;
using TaskManagerApp.Services;
using TaskManagerApp.Data;
using Microsoft.EntityFrameworkCore;

namespace Tests
{
    public class AuthServiceTests
    {
        private AppDbContext CreateInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: "TestAuthDB_" + System.Guid.NewGuid())
                .Options;

            var context = new AppDbContext(options);
            context.Database.EnsureCreated();
            return context;
        }

        private IDbContextFactory CreateMockFactory(AppDbContext context)
        {
            var mockFactory = new Mock<IDbContextFactory>();
            mockFactory.Setup(f => f.CreateContext()).Returns(context);
            return mockFactory.Object;
        }

        [Fact]
        public async Task RegisterUserAsync_ValidCredentials_CreatesUser()
        {
            using var context = CreateInMemoryDbContext();
            var factory = CreateMockFactory(context);
            var service = new AuthService(factory);

            var result = await service.RegisterUserAsync("newuser", "SecurePass123", "new@test.com");

            Assert.True(result);

            var user = context.Users.FirstOrDefault(u => u.Username == "newuser");
            Assert.NotNull(user);
            Assert.Equal("new@test.com", user.Email);
            Assert.NotEmpty(user.PasswordHash);
        }

        [Fact]
        public async Task RegisterUserAsync_DuplicateUsername_ReturnsFalse()
        {
            using var context = CreateInMemoryDbContext();
            var factory = CreateMockFactory(context);
            var service = new AuthService(factory);

            var first = await service.RegisterUserAsync("duplicate", "Pass123", "test1@test.com");
            var second = await service.RegisterUserAsync("duplicate", "Pass456", "test2@test.com");

            Assert.True(first);
            Assert.False(second);
        }

        [Fact]
        public async Task AuthenticateAsync_ValidCredentials_ReturnsUser()
        {
            using var context = CreateInMemoryDbContext();
            var factory = CreateMockFactory(context);
            var service = new AuthService(factory);

            await service.RegisterUserAsync("testuser", "CorrectPass", "test@test.com");

            var user = await service.AuthenticateAsync("testuser", "CorrectPass");

            Assert.NotNull(user);
            Assert.Equal("testuser", user.Username);
            Assert.Equal("test@test.com", user.Email);
        }

        [Fact]
        public async Task AuthenticateAsync_WrongPassword_ReturnsNull()
        {
            using var context = CreateInMemoryDbContext();
            var factory = CreateMockFactory(context);
            var service = new AuthService(factory);

            await service.RegisterUserAsync("testuser", "CorrectPass", "test@test.com");

            var user = await service.AuthenticateAsync("testuser", "WrongPass");

            Assert.Null(user);
        }

        [Fact]
        public async Task AuthenticateAsync_NonExistentUser_ReturnsNull()
        {
            using var context = CreateInMemoryDbContext();
            var factory = CreateMockFactory(context);
            var service = new AuthService(factory);

            var user = await service.AuthenticateAsync("nonexistent", "any");

            Assert.Null(user);
        }

        [Fact]
        public async Task RegisterUserAsync_DuplicateEmail_ReturnsFalse()
        {
            using var context = CreateInMemoryDbContext();
            var factory = CreateMockFactory(context);
            var service = new AuthService(factory);

            var first = await service.RegisterUserAsync("user1", "Pass123", "duplicate@test.com");
            var second = await service.RegisterUserAsync("user2", "Pass456", "duplicate@test.com");

            Assert.True(first);
            Assert.False(second);
        }

        [Fact]
        public async Task AuthenticateAsync_EmptyPassword_ReturnsNull()
        {
            using var context = CreateInMemoryDbContext();
            var factory = CreateMockFactory(context);
            var service = new AuthService(factory);

            var user = await service.AuthenticateAsync("testuser", "");

            Assert.Null(user);
        }
    }
}