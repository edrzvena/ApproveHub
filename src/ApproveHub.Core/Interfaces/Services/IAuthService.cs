using ApproveHub.Core.Enums;

namespace ApproveHub.Core.Interfaces.Services;

public interface IAuthService
{
    Task<LoginResult> LoginAsync(string email, string password, bool rememberMe);
    Task LogoutAsync();
}