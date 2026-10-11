using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WallyWombatsAdmin.Models;

namespace WallyWombatsAdmin.Controllers;

public class HomeController : Controller
{
    private readonly WWContext _db;

    public HomeController(WWContext db) => _db = db;

    public IActionResult Index()
    {
        ViewData["Locations"] = _db.Location.Count();
        ViewData["Prices"] = _db.GeneralAdmission.Count();
        ViewData["Parties"] = _db.PartyPackage.Count();
        ViewData["Friends"] = _db.Friends.Count();
        ViewData["Notes"] = _db.Testimonial.Count();
        ViewData["Videos"] = _db.SocialCards.Count();
        ViewData["Subscribers"] = _db.Subscribers.Count();
        return View();
    }

    [AllowAnonymous]
    public IActionResult Error() => View();
}
