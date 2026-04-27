using Microsoft.AspNetCore.Mvc;
using GameWebServer.Data;
using GameWebServer.Models;


namespace GameWebServer.Controllers;

public class ReviewsController : Controller
{
    private readonly AppDb _db;

    public ReviewsController(AppDb db)
    {
        _db = db;
    }

    public IActionResult Index()
    {
        return View(_db.GetReviews());
    }

    [HttpPost]
    public IActionResult Add(Review r)
    {
        _db.AddReview(r);
        return RedirectToAction("Index");
    }
}