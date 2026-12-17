using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ProbaStudio.Data;
using ProbaStudio.Models;
using ProbaStudio.ViewModels;

namespace ProbaStudio.Controllers;

public class AccountController(UserManager<ApplicationUser> users, SignInManager<ApplicationUser> signIn,
    ApplicationDbContext db) : Controller
{
    [HttpGet]
    public IActionResult Login(string? returnUrl) => View(new LoginForm { ReturnUrl = returnUrl });

    [HttpPost]
    public async Task<IActionResult> Login(LoginForm form)
    {
        if (!ModelState.IsValid) return View(form);
        var result = await signIn.PasswordSignInAsync(form.Email.Trim(), form.Password, false, true);
        if (result.Succeeded) return AfterLogin(form.ReturnUrl);

        ModelState.AddModelError("", result.IsLockedOut
            ? "Zbyt wiele prób logowania. Spróbuj ponownie za kilka minut."
            : "Adres e-mail lub hasło są nieprawidłowe.");
        return View(form);
    }

    [HttpGet]
    public IActionResult Register(string? returnUrl) => View(new RegisterForm { ReturnUrl = returnUrl });

    [HttpPost]
    public async Task<IActionResult> Register(RegisterForm form)
    {
        if (!ModelState.IsValid) return View(form);
        var email = form.Email.Trim();
        var user = new ApplicationUser { UserName = email, Email = email };
        await using var transaction = await db.Database.BeginTransactionAsync();
        var result = await users.CreateAsync(user, form.Password);
        if (!result.Succeeded)
        {
            if (result.Errors.Any(e => e.Code.StartsWith("Password")))
                ModelState.AddModelError("Password", "Hasło musi mieć co najmniej 8 znaków, małą i wielką literę, cyfrę i znak specjalny.");
            else
                ModelState.AddModelError("Email", "Adres jest nieprawidłowy lub już zajęty.");
            return View(form);
        }

        if (!(await users.AddToRoleAsync(user, "User")).Succeeded)
        {
            ModelState.AddModelError("", "Nie udało się utworzyć konta. Spróbuj ponownie.");
            return View(form);
        }
        await transaction.CommitAsync();
        await signIn.SignInAsync(user, false);
        return AfterLogin(form.ReturnUrl);
    }

    private IActionResult AfterLogin(string? returnUrl) =>
        Url.IsLocalUrl(returnUrl) ? LocalRedirect(returnUrl) : RedirectToAction("Index", "Home");

    [Authorize, HttpPost]
    public async Task<IActionResult> Logout()
    {
        await signIn.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    public IActionResult AccessDenied() => StatusCode(403);
}
