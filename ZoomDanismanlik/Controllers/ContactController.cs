using Microsoft.AspNetCore.Mvc;

namespace ZoomDanismanlik.Controllers
{
    public class ContactController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
