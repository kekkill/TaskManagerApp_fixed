using Microsoft.Extensions.DependencyInjection;
using TaskManagerApp.Services;
using Xunit;
using Microsoft.EntityFrameworkCore;

namespace Tests;

public class AuthServiceTests : TestBase
{
    [Fact]
    public async Task RegisterUserAsync_ValidCredentials_CreatesUser()
    {
        var service = ServiceProvider.GetRequiredService<AuthService>();

        var result = await service.RegisterUserAsync("newuser", "SecurePass123", "new@test.com");

        Assert.True(result);

        using var context = ContextFactory.CreateContext();
        var user = await context.Users.SingleOrDefaultAsync(u => u.Username == "newuser");
        Assert.NotNull(user);
        Assert.Equal("new@test.com", user!.Email);
    }

    [Fact]
    public async Task RegisterUserAsync_DuplicateUsername_ReturnsFalse()
    {
        var service = ServiceProvider.GetRequiredService<AuthService>();

        var first = await service.RegisterUserAsync("duplicate", "Pass123", "test1@test.com");
        var second = await service.RegisterUserAsync("duplicate", "Pass456", "test2@test.com");

        Assert.True(first);
        Assert.False(second);
    }

    [Fact]
    public async Task AuthenticateAsync_ValidCredentials_ReturnsUser()
    {
        var service = ServiceProvider.GetRequiredService<AuthService>();
        await service.RegisterUserAsync("testuser", "CorrectPass", "test@test.com");

        var user = await service.AuthenticateAsync("testuser", "CorrectPass");

        Assert.NotNull(user);
        Assert.Equal("testuser", user!.Username);
    }

    [Fact]
    public async Task AuthenticateAsync_WrongPassword_ReturnsNull()
    {
        var service = ServiceProvider.GetRequiredService<AuthService>();
        await service.RegisterUserAsync("testuser", "CorrectPass", "test@test.com");

        var user = await service.AuthenticateAsync("testuser", "WrongPass");

        Assert.Null(user);
    }

    [Fact]
    public async Task AuthenticateAsync_NonExistentUser_ReturnsNull()
    {
        var service = ServiceProvider.GetRequiredService<AuthService>();

        var user = await service.AuthenticateAsync("nonexistent", "any");

        Assert.Null(user);
    }
}