using Microsoft.AspNetCore.Mvc;

namespace ZoomDanismanlik.ViewComponentControllers
{
    public class FooterViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
