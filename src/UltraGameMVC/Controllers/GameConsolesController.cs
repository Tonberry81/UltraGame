using Microsoft.AspNetCore.Mvc;

namespace UltraGameMVC.Controllers
{
    public class GameConsolesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
