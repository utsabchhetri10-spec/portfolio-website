using Microsoft.AspNetCore.Mvc;
using EduBridge_WAPP.Data;
using Microsoft.EntityFrameworkCore;

namespace EduBridge_WAPP.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _db;

        public HomeController(ApplicationDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            var courses = _db.Courses
                .Where(c => c.Status == "Published")
                .Take(3)
                .ToList();

            return View(courses);
        }

        public IActionResult Error()
        {
            return View();
        }
    }
}
