using ApproveHub.Core.Enums;
using ApproveHub.Core.Interfaces.Services;

namespace ApproveHub.Tests.Fakes;

public class FakeAuthService : IAuthService
{
    public LoginResult ResultToReturn { get; set; } = LoginResult.Success;

    public int LoginCallCount { get; private set; }
    public string? LastEmail { get; private set; }
    public bool LogoutCalled { get; private set; }

    public Task<LoginResult> LoginAsync(string email, string password, bool rememberMe)
    {
        LoginCallCount++;
        LastEmail = email;
        return Task.FromResult(ResultToReturn);
    }

    public Task LogoutAsync()
    {
        LogoutCalled = true;
        return Task.CompletedTask;
    }
}