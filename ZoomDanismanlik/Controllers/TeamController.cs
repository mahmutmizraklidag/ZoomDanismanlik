using Microsoft.AspNetCore.Mvc;
using ZoomDanismanlik.Data;

namespace ZoomDanismanlik.Controllers
{
    public class TeamController : Controller
    {
        private readonly DatabaseContext _context;

        public TeamController(DatabaseContext Context)
        {
            _context = Context;
        }
        [Route("Ekibimiz")]
        public IActionResult Index()
        {
            var model = _context.Teams.ToList();
           

            return View(model);
        }
    }
}
