using Microsoft.AspNetCore.Mvc;
using WallyWombatsAdmin.Models;

namespace WallyWombatsAdmin.Controllers;

public class StaffController : Controller
{
    private readonly WWContext _db;

    public StaffController(WWContext db) => _db = db;

    public IActionResult Index() =>
        View(_db.Users.OrderBy(u => u.UserName).ToList());

    [HttpPost]
    public IActionResult Add(string userName, string password, string? firstName, string? lastName)
    {
        userName = (userName ?? "").Trim();
        if (userName.Length == 0 || string.IsNullOrWhiteSpace(password))
        {
            TempData["Saved"] = "Username and password are both required.";
            return RedirectToAction(nameof(Index));
        }
        if (_db.Users.Any(u => u.UserName == userName))
        {
            TempData["Saved"] = "That username is already in use.";
            return RedirectToAction(nameof(Index));
        }

        var user = new Users
        {
            UserName = userName,
            FirstName = firstName,
            LastName = lastName,
            IsActive = true,
            DateCreated = DateTime.UtcNow
        };
        user.Password = Passwords.Hash(user, password);
        _db.Users.Add(user);
        _db.SaveChanges();
        TempData["Saved"] = userName + " can log in.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Reset(int id, string password)
    {
        var user = _db.Users.Find(id);
        if (user == null || string.IsNullOrWhiteSpace(password)) return RedirectToAction(nameof(Index));
        user.Password = Passwords.Hash(user, password);
        _db.SaveChanges();
        TempData["Saved"] = "Password updated for " + user.UserName + ".";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Active(int id, bool isActive)
    {
        var user = _db.Users.Find(id);
        if (user != null)
        {
            user.IsActive = isActive;
            _db.SaveChanges();
        }
        return RedirectToAction(nameof(Index));
    }
}
