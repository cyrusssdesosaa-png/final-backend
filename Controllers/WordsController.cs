using Microsoft.AspNetCore.Mvc;
using WallyWombatsAdmin.Models;

namespace WallyWombatsAdmin.Controllers;

public class WordsController : Controller
{
    private readonly WWContext _db;

    public WordsController(WWContext db) => _db = db;

    public IActionResult Index() =>
        View(_db.SiteSettings.OrderBy(s => s.SettingKey).ToList());

    [HttpPost]
    public IActionResult Save(List<SiteSetting> rows)
    {
        foreach (var row in rows)
        {
            var saved = _db.SiteSettings.Find(row.Id);
            if (saved == null) continue;
            saved.SettingValue = row.SettingValue;
        }
        _db.SaveChanges();
        TempData["Saved"] = "Words and links saved.";
        return RedirectToAction(nameof(Index));
    }
}
