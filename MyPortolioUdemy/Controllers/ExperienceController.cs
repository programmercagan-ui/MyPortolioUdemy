using Microsoft.AspNetCore.Mvc;
using MyPortolioUdemy.DAL.Context;
using MyPortolioUdemy.DAL.Entities;

namespace MyPortolioUdemy.Controllers
{
    public class ExperienceController : Controller
    {
        MyPortfolioContext context = new MyPortfolioContext();
        public IActionResult ExperienceList()
        {
            var values = context.experiences.ToList();
            return View(values);
        }
        [HttpGet]
        public IActionResult CreateExperience()
        {
            { return View(); }
        }
        [HttpPost]
        public IActionResult CreateExperience(Experience experience)
        {
            context.experiences.Add(experience);
            context.SaveChanges();
            return RedirectToAction("ExperienceList");
        }
        public IActionResult DeleteExperience(int id)
        {
            var value = context.experiences.Find(id);
            context.experiences.Remove(value);
            context.SaveChanges();
            return RedirectToAction("ExperienceList");
        }
        public IActionResult UpdateExperience(int id)
        {
            var value = context.experiences.Find(id);
            return View(value);
        }
    }
}


