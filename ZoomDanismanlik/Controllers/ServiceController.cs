using Microsoft.AspNetCore.Mvc;

namespace ZoomDanismanlik.Controllers
{
    public class ServiceController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Detail()
        {
            return View();
        }
    }
}
