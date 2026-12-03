using Microsoft.AspNetCore.Mvc;

namespace APIGestao.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
