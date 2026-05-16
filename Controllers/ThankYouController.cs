using Microsoft.AspNetCore.Mvc;

namespace GPT5_5.Controllers;

public class ThankYouController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }
}
