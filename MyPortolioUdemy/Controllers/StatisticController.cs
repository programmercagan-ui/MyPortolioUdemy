using Microsoft.AspNetCore.Mvc;
using MyPortolioUdemy.DAL.Context;

namespace MyPortolioUdemy.Controllers
{
    public class StatisticController : Controller
    {
        MyPortfolioContext context= new MyPortfolioContext();
        public IActionResult Index()
        {
            ViewBag.v1 = context.skills.Count();
            ViewBag.v2 = context.messages.Count();
            ViewBag.v3 = context.messages.Where(x => x.Israte == false).Count();
            ViewBag.v4 = context.messages.Where(x => x.Israte == true).Count();
            return View();
        }
    }
}
