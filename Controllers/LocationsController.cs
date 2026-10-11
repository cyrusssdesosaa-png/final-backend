using Microsoft.AspNetCore.Mvc;
using WallyWombatsAdmin.Models;

namespace WallyWombatsAdmin.Controllers;

public class LocationsController : Controller
{
    private readonly WWContext _db;

    public LocationsController(WWContext db) => _db = db;

    public IActionResult Index() =>
        View(_db.Location.OrderBy(l => l.SortOrder).ToList());

    public IActionResult Edit(int id)
    {
        var loc = _db.Location.Find(id);
        if (loc == null) return NotFound();
        return View(loc);
    }

    [HttpPost]
    public IActionResult Edit(Location input)
    {
        var loc = _db.Location.Find(input.Id);
        if (loc == null) return NotFound();
        loc.Name = input.Name.Trim();
        loc.Slug = input.Slug.Trim().ToLowerInvariant();
        loc.Address = input.Address;
        loc.Phone = input.Phone;
        loc.Email = input.Email;
        loc.HoursMonFri = input.HoursMonFri;
        loc.HoursSatSun = input.HoursSatSun;
        loc.TicketsUrl = input.TicketsUrl;
        loc.WaiverUrl = input.WaiverUrl;
        loc.YoutubeUrl = input.YoutubeUrl;
        loc.HeroImageUrl = input.HeroImageUrl;
        loc.MapEmbedUrl = input.MapEmbedUrl;
        loc.SortOrder = input.SortOrder;
        loc.Latitude = input.Latitude;
        loc.Longitude = input.Longitude;
        loc.IsActive = input.IsActive;
        loc.ShowPromo = input.ShowPromo;
        loc.PromoHeadline = input.PromoHeadline;
        loc.PromoBody = input.PromoBody;
        _db.SaveChanges();
        TempData["Saved"] = loc.Name + " saved.";
        return RedirectToAction(nameof(Index));
    }
}
