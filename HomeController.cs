using Microsoft.AspNetCore.Mvc;

namespace EventEase_POE.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}