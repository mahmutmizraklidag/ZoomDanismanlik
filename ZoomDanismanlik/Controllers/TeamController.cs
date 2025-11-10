using Microsoft.AspNetCore.Mvc;

namespace ZoomDanismanlik.Controllers
{
    public class TeamController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
