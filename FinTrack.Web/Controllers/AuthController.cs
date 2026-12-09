using FinTrack.Application.Auth;
using FinTrack.Application.Users;
using FinTrack.Web.Authentication;
using FinTrack.Web.Formatting;
using FinTrack.Web.Resources;
using FinTrack.Web.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace FinTrack.Web.Controllers
{
    // Přihlášení, registrace a odhlášení
    [AllowAnonymous]
    public class AuthController : Controller
    {
        private readonly IAuthService _authService;
        private readonly IStringLocalizer<Language> _localizer;

        public AuthController(IAuthService authService, IStringLocalizer<Language> localizer)
        {
            _authService = authService;
            _localizer = localizer;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToLocal(returnUrl);
            }

            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _authService.ValidateLoginAsync(model.Email, model.Password, cancellationToken);
            if (user is null)
            {
                ModelState.AddModelError(string.Empty, _localizer["ERR_INVALID_LOGIN"]);
                return View(model);
            }

            await SignInAsync(user, model.RememberMe);
            return RedirectToLocal(model.ReturnUrl);
        }

        [HttpGet]
        public IActionResult Register()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction(nameof(HomeController.Index), "Home");
            }

            return View(new RegisterViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _authService.RegisterAsync(
                new RegisterRequest(model.Email, model.Password, model.DisplayName), cancellationToken);
            if (!result.Succeeded)
            {
                ModelState.AddModelError(string.Empty, _localizer[result.ErrorKey!]);
                return View(model);
            }

            await SignInAsync(result.Value!, isPersistent: false);
            TempData[AlertKeys.Success] = _localizer["MSG_REGISTERED"].Value;
            return RedirectToAction(nameof(HomeController.Index), "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            TempData[AlertKeys.Success] = _localizer["MSG_LOGGED_OUT"].Value;
            return RedirectToAction(nameof(Login));
        }

        private Task SignInAsync(UserDto user, bool isPersistent)
        {
            return HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                UserPrincipalFactory.Create(user),
                new AuthenticationProperties { IsPersistent = isPersistent });
        }

        // Ochrana proti open redirect
        private IActionResult RedirectToLocal(string? returnUrl)
        {
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }

            return RedirectToAction(nameof(HomeController.Index), "Home");
        }
    }
}
