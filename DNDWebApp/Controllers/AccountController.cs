using DNDWebApp.Data;
using DNDWebApp.Data.DataBase;
using DNDWebApp.Models;
using DNDWebApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DNDWebApp.Controllers;

[AllowAnonymous]
public sealed class AccountController : Controller
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly SignInManager<IdentityUser> _signInManager;
    private readonly ApplicationDbContext _db;
    private readonly PlayerService _playService;


    public AccountController(
        UserManager<IdentityUser> userManager,
        SignInManager<IdentityUser> signInManager,
        ApplicationDbContext db, DnDContext _context, PlayerService playService)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _db = db;
        _playService = playService;
    }

    [HttpGet]
    public IActionResult Register() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var user = new IdentityUser
        {
            UserName = model.UserName.Trim(),
            Email = model.Email.Trim()
        };

        var result = await _userManager.CreateAsync(user, model.Password);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                var message = error.Code switch
                {
                    "DuplicateUserName" => "That username is already taken.",
                    "DuplicateEmail" => "An account with that email already exists.",
                    "PasswordTooShort" => "The password does not meet the minimum length requirement.",
                    _ => error.Description
                };
                ModelState.AddModelError(string.Empty, message);
            }

            return View(model);
        }

        await _playService.CreateDefaultPlayerAsync(user.Id, user.UserName);

        await _signInManager.SignInAsync(user, isPersistent: false);
        return RedirectToAction("Dashboard", "Story");
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null) => View(new LoginViewModel { ReturnUrl = returnUrl });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = await _signInManager.PasswordSignInAsync(
            model.UserName.Trim(), model.Password, model.RememberMe, lockoutOnFailure: false);

        if (result.Succeeded)
            return !string.IsNullOrWhiteSpace(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl)
                ? LocalRedirect(model.ReturnUrl)
                : RedirectToAction("Dashboard", "Story");

        // Deliberately do not reveal whether the username or password was incorrect.
        ModelState.AddModelError(string.Empty, "Invalid username or password.");
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction(nameof(Login));
    }
}
