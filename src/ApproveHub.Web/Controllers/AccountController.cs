using ApproveHub.Core.Enums;
using ApproveHub.Core.Interfaces.Services;
using ApproveHub.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace ApproveHub.Web.Controllers;

public class AccountController(IAuthService authService) : Controller
{
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Home");

        return View(new LoginViewModel { ReturnUrl = returnUrl });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = await authService.LoginAsync(model.Email, model.Password, model.RememberMe);

        if (result == LoginResult.Success)
        {
            if (Url.IsLocalUrl(model.ReturnUrl))
                return Redirect(model.ReturnUrl);

            return RedirectToAction("Index", "Home");
        }

        var message = result == LoginResult.LockedOut
            ? "Akun kamu dikunci sementara karena terlalu banyak percobaan gagal. Coba lagi dalam 15 menit."
            : "Email atau password salah.";

        ModelState.AddModelError(string.Empty, message);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await authService.LogoutAsync();
        return RedirectToAction(nameof(Login));
    }
}