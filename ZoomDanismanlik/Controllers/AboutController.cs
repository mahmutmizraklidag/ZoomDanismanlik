using Microsoft.AspNetCore.Mvc;

namespace ZoomDanismanlik.Controllers
{
    public class AboutController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
