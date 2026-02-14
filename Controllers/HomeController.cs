using Microsoft.AspNetCore.Mvc;
using mis6.Models;
using System.Diagnostics;

namespace mis6.Controllers
{
    public class HomeController : Controller
    {
        private Mis6Context _context;
        public HomeController(Mis6Context mis6continst) { _context = mis6continst; }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Gtkj()
        {
            return View();
        }

        [HttpGet]
        public IActionResult kaiorangejuice()
        {
            return View();
        }


        [HttpPost]

        public IActionResult kaiorangejuice(Film response)
        {
            _context.Films.Add(response);
            _context.SaveChanges();
            return View("confirmation", response);
        }
    }
}
