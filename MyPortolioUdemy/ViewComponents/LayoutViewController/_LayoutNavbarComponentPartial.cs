using Microsoft.AspNetCore.Mvc;

namespace MyPortolioUdemy.ViewComponents.LayoutViewController
{
    public class _LayoutNavbarComponentPartial : ViewComponent


    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
