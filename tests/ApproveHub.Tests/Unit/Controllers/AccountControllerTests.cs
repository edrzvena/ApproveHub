using ApproveHub.Core.Enums;
using ApproveHub.Tests.Fakes;
using ApproveHub.Web.Controllers;
using ApproveHub.Web.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.AspNetCore.Routing;

namespace ApproveHub.Tests.Unit.Controllers;

public class AccountControllerTests
{
    private readonly FakeAuthService _authService = new();

    private AccountController CreateController()
    {
        var actionContext = new ActionContext(
            new DefaultHttpContext(),
            new RouteData(),
            new ControllerActionDescriptor());

        return new AccountController(_authService)
        {
            ControllerContext = new ControllerContext(actionContext),
            Url = new UrlHelper(actionContext)
        };
    }

    private static LoginViewModel ValidModel(string? returnUrl = null) => new()
    {
        Email = "admin@approvehub.local",
        Password = "Rahasia123!",
        ReturnUrl = returnUrl
    };

    [Fact]
    public async Task Login_Success_WithoutReturnUrl_RedirectsToHome()
    {
        // Arrange
        _authService.ResultToReturn = LoginResult.Success;
        var controller = CreateController();

        // Act
        var result = await controller.Login(ValidModel());

        // Assert
        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Index", redirect.ActionName);
        Assert.Equal("Home", redirect.ControllerName);
        Assert.Equal(1, _authService.LoginCallCount);
        Assert.Equal("admin@approvehub.local", _authService.LastEmail);
    }

    [Fact]
    public async Task Login_Success_WithLocalReturnUrl_RedirectsToReturnUrl()
    {
        var controller = CreateController();

        var result = await controller.Login(ValidModel("/Admin/Departments"));

        var redirect = Assert.IsType<RedirectResult>(result);
        Assert.Equal("/Admin/Departments", redirect.Url);
    }

    [Theory]
    [InlineData("https://evil.com")]
    [InlineData("http://evil.com/Account/Login")]
    [InlineData("//evil.com")]
    public async Task Login_Success_WithExternalReturnUrl_RedirectsToHome(string returnUrl)
    {
        var controller = CreateController();

        var result = await controller.Login(ValidModel(returnUrl));

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Index", redirect.ActionName);
        Assert.Equal("Home", redirect.ControllerName);
    }

    [Fact]
    public async Task Login_InvalidCredentials_ReturnsViewWithErrorMessage()
    {
        _authService.ResultToReturn = LoginResult.InvalidCredentials;
        var controller = CreateController();
        var model = ValidModel();

        var result = await controller.Login(model);

        var view = Assert.IsType<ViewResult>(result);
        Assert.Same(model, view.Model);
        Assert.False(controller.ModelState.IsValid);
        var error = Assert.Single(controller.ModelState[string.Empty]!.Errors);
        Assert.Equal("Email atau password salah.", error.ErrorMessage);
    }

    [Fact]
    public async Task Login_LockedOut_ReturnsViewWithLockoutMessage()
    {
        _authService.ResultToReturn = LoginResult.LockedOut;
        var controller = CreateController();

        var result = await controller.Login(ValidModel());

        Assert.IsType<ViewResult>(result);
        var error = Assert.Single(controller.ModelState[string.Empty]!.Errors);
        Assert.Contains("dikunci", error.ErrorMessage);
    }

    [Fact]
    public async Task Login_InvalidModelState_ReturnsViewWithoutCallingAuthService()
    {
        var controller = CreateController();
        controller.ModelState.AddModelError(nameof(LoginViewModel.Email), "Email wajib diisi.");

        var result = await controller.Login(ValidModel());

        Assert.IsType<ViewResult>(result);
        Assert.Equal(0, _authService.LoginCallCount);
    }

    [Fact]
    public async Task Logout_SignsOutAndRedirectsToLogin()
    {
        var controller = CreateController();

        var result = await controller.Logout();

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Login", redirect.ActionName);
        Assert.True(_authService.LogoutCalled);
    }
}