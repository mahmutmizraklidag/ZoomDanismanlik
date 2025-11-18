using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Storage;
using ZoomDanismanlik.Data;

namespace ZoomDanismanlik.Controllers
{
    public class BlogController : Controller
    {
        private readonly DatabaseContext _context;

        public BlogController(DatabaseContext context)
        {
            _context = context;
        }
        [Route("blog")]
        public IActionResult Index()
        {
            var model= _context.Blogs.ToList();
            return View(model);
        }
        [HttpGet("blog/{slug}")]
        public IActionResult Detail(string slug)
        {
            var blog = _context.Blogs.FirstOrDefault(b => b.Slug == slug);
            return View(blog);
        }
    }
}
