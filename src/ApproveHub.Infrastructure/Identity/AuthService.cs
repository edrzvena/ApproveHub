using ApproveHub.Core.Enums;
using ApproveHub.Core.Interfaces.Services;
using Microsoft.AspNetCore.Identity;

namespace ApproveHub.Infrastructure.Identity;

public class AuthService(SignInManager<ApplicationUser> signInManager) : IAuthService
{
    public async Task<LoginResult> LoginAsync(string email, string password, bool rememberMe)
    {
        var result = await signInManager.PasswordSignInAsync(
            email, password, rememberMe, lockoutOnFailure: true);

        if (result.Succeeded)
            return LoginResult.Success;

        if (result.IsLockedOut)
            return LoginResult.LockedOut;

        return LoginResult.InvalidCredentials;
    }

    public Task LogoutAsync() => signInManager.SignOutAsync();
}