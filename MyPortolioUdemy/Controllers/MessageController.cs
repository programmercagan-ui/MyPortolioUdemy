using Microsoft.AspNetCore.Mvc;
using MyPortolioUdemy.DAL.Context;

namespace MyPortolioUdemy.Controllers
{
    public class MessageController : Controller
    {
       MyPortfolioContext context= new MyPortfolioContext();

        public IActionResult Inbox()
        {
            var values = context.messages.ToList();
            return View(values);
        }
        public IActionResult ChangeIsReadTrue(int id)
        {
            var value = context.messages.Find(id);
            value.Israte = true;
            context.SaveChanges();
            return View("Inbox");
        }
        public IActionResult ChangeIsReadFalse(int id)
        {
            var value = context.messages.Find(id);
            value.Israte = false;
            context.SaveChanges();
            return View("Inbox");
        }
    }
}
