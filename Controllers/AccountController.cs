using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WallyWombatsAdmin.Models;

namespace WallyWombatsAdmin.Controllers;

[AllowAnonymous]
public class AccountController : Controller
{
    private readonly WWContext _db;

    public AccountController(WWContext db) => _db = db;

    [HttpGet("/account/login")]
    public IActionResult Login() => View();

    [HttpPost("/account/login")]
    public async Task<IActionResult> Login(string userName, string password)
    {
        Users? user;
        try
        {
            user = _db.Users.FirstOrDefault(u => u.UserName == userName);
        }
        catch (Exception)
        {
            ViewData["Error"] = "The admin cannot reach the database yet.";
            return View();
        }

        if (user == null || !user.IsActive || !Passwords.Check(user, password, _db))
        {
            ViewData["Error"] = "That username or password is not right.";
            return View();
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, user.UserName ?? "admin"),
            new(ClaimTypes.NameIdentifier, user.Id.ToString())
        };
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme)));
        return RedirectToAction("Index", "Home");
    }

    [Authorize]
    [HttpPost("/account/logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }
}
