using Microsoft.AspNetCore.Mvc;
using WallyWombatsAdmin.Models;

namespace WallyWombatsAdmin.Controllers;

public class PricesController : Controller
{
    private readonly WWContext _db;

    public PricesController(WWContext db) => _db = db;

    public IActionResult Index(int? locationId)
    {
        var locations = _db.Location.OrderBy(l => l.SortOrder).ToList();
        var current = locations.FirstOrDefault(l => l.Id == locationId) ?? locations.FirstOrDefault();
        ViewData["Locations"] = locations;
        ViewData["Current"] = current;
        var rows = current == null
            ? new List<GeneralAdmission>()
            : _db.GeneralAdmission.Where(g => g.LocationId == current.Id && g.GACategory != "Weekend")
                .OrderBy(g => g.GACategory).ThenBy(g => g.GAPrice).ThenBy(g => g.GAName).ToList();
        return View(rows);
    }

    [HttpPost]
    public IActionResult Save(int locationId, List<GeneralAdmission> rows)
    {
        foreach (var row in rows)
        {
            var saved = _db.GeneralAdmission.FirstOrDefault(g => g.Id == row.Id && g.LocationId == locationId);
            if (saved == null) continue;
            saved.GAName = row.GAName;
            saved.GAPrice = row.GAPrice;
            saved.GAInclusion = row.GAInclusion;
            saved.GACategory = row.GACategory;
            saved.GAGroup = row.GACategory;
        }
        _db.SaveChanges();
        TempData["Saved"] = "Prices saved.";
        return RedirectToAction(nameof(Index), new { locationId });
    }

    [HttpPost]
    public IActionResult Add(int locationId, string category, string name, decimal price, string? inclusion)
    {
        _db.GeneralAdmission.Add(new GeneralAdmission
        {
            LocationId = locationId,
            GACategory = category,
            GAGroup = category,
            GAName = name,
            GAPrice = price,
            GAInclusion = inclusion
        });
        _db.SaveChanges();
        return RedirectToAction(nameof(Index), new { locationId });
    }
}
