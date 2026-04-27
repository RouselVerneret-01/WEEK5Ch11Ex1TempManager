using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using TempManager.Models;

namespace TempManager.Controllers
{
    public class ValidationController : Controller
    {
        private TempManagerContext context;

        public ValidationController(TempManagerContext ctx)
        {
            context = ctx;
        }

        public JsonResult CheckDate(string date)
        {
            if (DateTime.TryParse(date, out DateTime parsedDate))
            {
                var temp = context.Temps
                    .FirstOrDefault(t => t.Date == parsedDate);

                if (temp == null)
                {
                    return Json(true); // valid
                }
            }

            return Json($"The date {date} is already in the database.");
        }
    }
}