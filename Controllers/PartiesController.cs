using Microsoft.AspNetCore.Mvc;
using WallyWombatsAdmin.Models;

namespace WallyWombatsAdmin.Controllers;

public class PartiesController : Controller
{
    private readonly WWContext _db;

    public PartiesController(WWContext db) => _db = db;

    public IActionResult Index(int? locationId)
    {
        var locations = _db.Location.OrderBy(l => l.SortOrder).ToList();
        var current = locations.FirstOrDefault(l => l.Id == locationId) ?? locations.FirstOrDefault();
        ViewData["Locations"] = locations;
        ViewData["Current"] = current;
        var rows = current == null
            ? new List<PartyPackage>()
            : _db.PartyPackage.Where(p => p.LocationId == current.Id)
                .OrderBy(p => p.Id).ToList();
        return View(rows);
    }

    [HttpPost]
    public IActionResult Save(int locationId, List<PartyPair> parties, List<PartyPackage> rows)
    {
        foreach (var pair in parties ?? new List<PartyPair>())
        {
            Apply(locationId, pair.WeekdayId, pair.Name, pair.WeekdayPrice, pair.Details, "Weekdays", pair.WeekdayImage);
            if (pair.WeekendId > 0)
                Apply(locationId, pair.WeekendId, pair.Name, pair.WeekendPrice, pair.Details, "Weekend", pair.WeekendImage);
        }

        foreach (var row in rows ?? new List<PartyPackage>())
        {
            var saved = _db.PartyPackage.FirstOrDefault(p => p.Id == row.Id && p.LocationId == locationId);
            if (saved == null) continue;
            saved.PackageName = row.PackageName;
            saved.PackagePrice = row.PackagePrice;
            saved.PackageDescription = row.PackageDescription;
            saved.PackageCategory = row.PackageCategory;
            saved.PackageImage = row.PackageImage;
        }

        _db.SaveChanges();
        TempData["Saved"] = "Party packages saved.";
        return RedirectToAction(nameof(Index), new { locationId });
    }

    private void Apply(int locationId, int id, string? name, decimal price, string? details, string category, string? image)
    {
        if (id <= 0) return;
        var saved = _db.PartyPackage.FirstOrDefault(p => p.Id == id && p.LocationId == locationId);
        if (saved == null) return;
        saved.PackageName = name;
        saved.PackagePrice = price;
        saved.PackageDescription = details;
        saved.PackageCategory = category;
        saved.PackageImage = image;
    }
}

public class PartyPair
{
    public int WeekdayId { get; set; }
    public int WeekendId { get; set; }
    public string? Name { get; set; }
    public decimal WeekdayPrice { get; set; }
    public decimal WeekendPrice { get; set; }
    public string? Details { get; set; }
    public string? WeekdayImage { get; set; }
    public string? WeekendImage { get; set; }
}
