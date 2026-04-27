using Microsoft.AspNetCore.Mvc;

namespace GameWebServer.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => View();
}