using Microsoft.AspNetCore.Mvc;
using WallyWombatsAdmin.Models;

namespace WallyWombatsAdmin.Controllers;

public class SubscribersController : Controller
{
    private readonly WWContext _db;

    public SubscribersController(WWContext db) => _db = db;

    public IActionResult Index()
    {
        var rows = _db.Subscribers.OrderByDescending(s => s.DateCreated).ToList();
        return View(rows);
    }

    [HttpPost]
    public IActionResult Delete(int id)
    {
        var row = _db.Subscribers.FirstOrDefault(s => s.Id == id);
        if (row != null)
        {
            _db.Subscribers.Remove(row);
            _db.SaveChanges();
        }
        return RedirectToAction(nameof(Index));
    }
}
