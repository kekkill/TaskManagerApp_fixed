using TaskManagerApp.Models;

namespace TaskManagerApp.Services;

public sealed class UserSession : IUserSession
{
    public User? CurrentUser { get; private set; }
    public bool IsAuthenticated => CurrentUser != null;

    public void SignIn(User user) => CurrentUser = user;
    public void SignOut() => CurrentUser = null;
}