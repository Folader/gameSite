using Microsoft.AspNetCore.Mvc;

namespace GameWebServer.Controllers;

public class NewsController : Controller
{
    public IActionResult Index() => View();
}
