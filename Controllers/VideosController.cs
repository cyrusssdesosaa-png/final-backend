using Microsoft.AspNetCore.Mvc;
using WallyWombatsAdmin.Models;

namespace WallyWombatsAdmin.Controllers;

public class VideosController : Controller
{
    public static readonly string[] Platforms = { "instagram", "tiktok", "youtube-shorts", "youtube-series", "facebook" };

    private readonly WWContext _db;

    public VideosController(WWContext db) => _db = db;

    public IActionResult Index(string? platform)
    {
        var current = Platforms.Contains(platform ?? "") ? platform! : "instagram";
        ViewData["Platform"] = current;
        var rows = _db.SocialCards.Where(c => c.Platform == current).OrderBy(c => c.SortOrder).ThenBy(c => c.Id).ToList();
        return View(rows);
    }

    [HttpPost]
    public IActionResult Save(string platform, List<SocialCard> rows)
    {
        foreach (var row in rows)
        {
            var saved = _db.SocialCards.FirstOrDefault(c => c.Id == row.Id && c.Platform == platform);
            if (saved == null) continue;
            saved.Title = row.Title ?? "";
            saved.Url = row.Url;
            saved.Thumbnail = row.Thumbnail;
            saved.YouTubeId = row.YouTubeId;
            saved.SortOrder = row.SortOrder;
            saved.IsActive = row.IsActive;
        }
        _db.SaveChanges();
        TempData["Saved"] = "Video cards saved.";
        return RedirectToAction(nameof(Index), new { platform });
    }

    [HttpPost]
    public IActionResult Add(string platform, string title, string? url, string? thumbnail, string? youTubeId)
    {
        var next = _db.SocialCards.Where(c => c.Platform == platform).Select(c => (int?)c.SortOrder).Max() ?? 0;
        _db.SocialCards.Add(new SocialCard
        {
            Platform = platform,
            Title = title,
            Url = url,
            Thumbnail = thumbnail,
            YouTubeId = string.IsNullOrWhiteSpace(youTubeId) ? null : youTubeId.Trim(),
            SortOrder = next + 1,
            IsActive = true
        });
        _db.SaveChanges();
        return RedirectToAction(nameof(Index), new { platform });
    }

    [HttpPost]
    public IActionResult Delete(int id, string platform)
    {
        var row = _db.SocialCards.Find(id);
        if (row != null)
        {
            _db.SocialCards.Remove(row);
            _db.SaveChanges();
        }
        return RedirectToAction(nameof(Index), new { platform });
    }
}
