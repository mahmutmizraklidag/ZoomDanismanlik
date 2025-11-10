using Microsoft.AspNetCore.Mvc;

namespace ZoomDanismanlik.ViewComponentControllers
{
    public class NavbarViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
