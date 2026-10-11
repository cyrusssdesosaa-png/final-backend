using Microsoft.AspNetCore.Mvc;
using WallyWombatsAdmin.Models;

namespace WallyWombatsAdmin.Controllers;

public class FriendsController : Controller
{
    private readonly WWContext _db;

    public FriendsController(WWContext db) => _db = db;

    public IActionResult Index() =>
        View(_db.Friends.OrderBy(f => f.SortOrder).ToList());

    public IActionResult Edit(int id)
    {
        var pal = _db.Friends.Find(id);
        if (pal == null) return NotFound();
        return View(pal);
    }

    [HttpPost]
    public IActionResult Edit(Friend input)
    {
        var pal = _db.Friends.Find(input.Id);
        if (pal == null) return NotFound();
        pal.Name = input.Name.Trim();
        pal.Slug = input.Slug.Trim().ToLowerInvariant();
        pal.ShortName = input.ShortName;
        pal.Tagline = input.Tagline;
        pal.Headline = input.Headline;
        pal.Greeting = input.Greeting;
        pal.Intro = input.Intro;
        pal.Story = input.Story;
        pal.Image = input.Image;
        pal.FactsText = input.FactsText;
        pal.LovesText = input.LovesText;
        pal.DidYouKnow = input.DidYouKnow;
        pal.SortOrder = input.SortOrder;
        pal.IsActive = input.IsActive;
        _db.SaveChanges();
        TempData["Saved"] = pal.Name + " saved.";
        return RedirectToAction(nameof(Index));
    }
}
