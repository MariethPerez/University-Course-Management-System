using Microsoft.AspNetCore.Mvc;
using UCMS.Filters;

namespace UCMS.Controllers
{
    [ActivityLogFilter]
    public class CourseController : Controller
    {

        //list of all courses
        public IActionResult Index()
        {
            return View();
        }

        // shows details of a specific course
        public IActionResult Details(int id)
        {
            return View();
        }

        // Simulates deleting a course
        public IActionResult Delete(int id)
        {
            // This will throw an exception on purpose so we can test Task 3
            throw new Exception("Cannot delete course: students are still enrolled.");
        }
    }
}
