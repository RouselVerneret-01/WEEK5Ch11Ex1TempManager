using Microsoft.AspNetCore.Mvc;
using System.Linq;
using TempManager.Models;

namespace TempManager.Controllers
{
    public class HomeController : Controller
    {
        private TempManagerContext context;

        public HomeController(TempManagerContext ctx)
        {
            context = ctx;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var temps = context.Temps
                .OrderBy(t => t.Date)
                .ToList();

            return View(temps);
        }

        [HttpGet]
        public ViewResult Add()
        {
            return View(new Temp());
        }

        [HttpPost]
        public IActionResult Add(Temp temp)
        {
            if (context.Temps.Any(t => t.Date == temp.Date))
            {
                ModelState.AddModelError(nameof(temp.Date), "Date already exists.");
            }

            if (ModelState.IsValid)
            {
                context.Temps.Add(temp);
                context.SaveChanges();
                return RedirectToAction("Index");
            }
            else
            {
                ModelState.AddModelError("", "Please correct all errors.");
                return View(temp);
            }
        }

        [HttpGet]
        public ViewResult Delete(int id)
        {
            var temp = context.Temps.Find(id);
            return View(temp);
        }

        [HttpPost]
        public RedirectToActionResult Delete(Temp temp)
        {
            context.Temps.Remove(temp);
            context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}