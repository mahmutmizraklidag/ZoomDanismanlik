using Microsoft.AspNetCore.Mvc;
using ZoomDanismanlik.Data;

namespace ZoomDanismanlik.Controllers
{
    public class AboutController : Controller
    {
        private readonly DatabaseContext _context;

        public AboutController(DatabaseContext context)
        {
            _context = context;
        }
        [Route("hakkimizda")]
        public IActionResult Index()
        {
            var model = _context.Abouts.FirstOrDefault();
            if (model == null) {
                return NotFound();
            }
            return View(model);
        }
    }
}
