using Microsoft.AspNetCore.Mvc;
using WallyWombatsAdmin.Models;

namespace WallyWombatsAdmin.Controllers;

public class NotesController : Controller
{
    private readonly WWContext _db;

    public NotesController(WWContext db) => _db = db;

    public IActionResult Index() =>
        View(_db.Testimonial.OrderByDescending(t => t.DateCreated).ToList());

    [HttpPost]
    public IActionResult Save(List<Testimonial> rows)
    {
        foreach (var row in rows)
        {
            var saved = _db.Testimonial.Find(row.Id);
            if (saved == null) continue;
            saved.CommentBy = row.CommentBy;
            saved.Comments = row.Comments;
        }
        _db.SaveChanges();
        TempData["Saved"] = "Family notes saved.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Add(string commentBy, string comments)
    {
        _db.Testimonial.Add(new Testimonial
        {
            CommentBy = commentBy,
            Comments = comments,
            DateCreated = DateTime.UtcNow
        });
        _db.SaveChanges();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Delete(int id)
    {
        var row = _db.Testimonial.Find(id);
        if (row != null)
        {
            _db.Testimonial.Remove(row);
            _db.SaveChanges();
        }
        return RedirectToAction(nameof(Index));
    }
}
