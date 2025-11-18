using Microsoft.AspNetCore.Mvc;
using ZoomDanismanlik.Data;

namespace ZoomDanismanlik.Controllers
{
    public class ServiceController : Controller
    {
        private readonly DatabaseContext _context;

        public ServiceController(DatabaseContext context)
        {
            _context = context;
        }

        [Route("hizmetlerimiz/{slug}")]
        public IActionResult Index(string slug)
        {
            var service = _context.Services.FirstOrDefault(s => s.Slug == slug);
            if (service == null)
            {
                return NotFound();
            }
            var model=_context.Services.Where(p => p.ParentId == service.Id).ToList();
            TempData["Title"] = service.Title;
            TempData["Meta_Title"] = service.MetaTitle;
            TempData["Desc"] = service.MetaDescription;
            TempData["Key"] = service.Keywords;
            return View(model);
        }
        [Route("hizmet-detay/{slug}")]
        public IActionResult Detail(string slug)
        {
            var service = _context.Services.FirstOrDefault(s => s.Slug == slug);
            if (service == null)
            {
                return NotFound();
            }
            return View(service);
        }
    }
}
