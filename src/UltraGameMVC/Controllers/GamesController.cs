using Microsoft.AspNetCore.Mvc;
using UltraGameMVC.Data;
using UltraGameMVC.Models;

namespace UltraGameMVC.Controllers
{
    public class GamesController : Controller
    {
        private readonly ApplicationDbContext _db;
        public GamesController(ApplicationDbContext db)
        {
            _db = db;
        }
        public IActionResult Index()
        {
            List<Game> objGameList = _db.Games.ToList();
            return View(objGameList);
        }
    }
}
