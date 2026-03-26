using Microsoft.AspNetCore.Mvc;

namespace UCMS.Controllers
{
    public class StudentController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        // shows student profile
        public IActionResult Profile()
        {
            return View();
        }

        // Shows course registration page
        public IActionResult Register()
        {
            return View();
        }
    }
}
