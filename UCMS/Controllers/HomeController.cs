using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using UCMS.Models;

namespace UCMS.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        // Action: Error
        public IActionResult Error()
        {
            return View();
        }
    }
}
