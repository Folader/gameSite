using Microsoft.AspNetCore.Mvc;

namespace GameWebServer.Controllers;

public class DonateController : Controller
{
    public IActionResult Index() => View();
}