using Microsoft.AspNetCore.Mvc;
using WallyWombatsAdmin.Models;

namespace WallyWombatsAdmin.Controllers;

public class QuestionsController : Controller
{
    private readonly WWContext _db;

    public QuestionsController(WWContext db) => _db = db;

    public IActionResult Index() => View(_db.FAQ.OrderBy(f => f.Id).ToList());

    [HttpPost]
    public IActionResult Save(List<FAQ> rows)
    {
        foreach (var row in rows)
        {
            var saved = _db.FAQ.Find(row.Id);
            if (saved == null) continue;
            saved.Question = row.Question;
            saved.Answer = row.Answer;
            saved.Category = string.IsNullOrWhiteSpace(row.Category) ? "General" : row.Category;
        }
        _db.SaveChanges();
        TempData["Saved"] = "Questions saved.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Add(string question, string answer)
    {
        _db.FAQ.Add(new FAQ { Category = "General", Question = question, Answer = answer });
        _db.SaveChanges();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Delete(int id)
    {
        var row = _db.FAQ.Find(id);
        if (row != null)
        {
            _db.FAQ.Remove(row);
            _db.SaveChanges();
        }
        return RedirectToAction(nameof(Index));
    }
}
