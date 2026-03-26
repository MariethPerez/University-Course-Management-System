using Microsoft.AspNetCore.Mvc.Filters;

namespace UCMS.Filters
{
    public class ActivityLogFilter : ActionFilterAttribute
    {

        // Runs BEFORE the action executes
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            // Get username — if nobody is logged in, show "Guest"
            string username = context.HttpContext.User.Identity?.Name ?? "Guest";

            // Get the controller and action names from the route
            string controller = context.RouteData.Values["controller"]?.ToString() ?? "Unknown";
            string action = context.RouteData.Values["action"]?.ToString() ?? "Unknown";

            
            DateTime startTime = DateTime.Now;
            context.HttpContext.Items["StartTime"] = startTime;

            // Print the log to the console
            Console.WriteLine("====== Activity Log — Start ======");
            Console.WriteLine($"  User       : {username}");
            Console.WriteLine($"  Controller : {controller}");
            Console.WriteLine($"  Action     : {action}");
            Console.WriteLine($"  Started at : {startTime:HH:mm:ss.fff}");
            Console.WriteLine("==================================");
        }

        // Runs AFTER the action executes
        public override void OnActionExecuted(ActionExecutedContext context)
        {
            // Recover the start time saved in OnActionExecuting
            DateTime startTime = (DateTime)context.HttpContext.Items["StartTime"]!;

            // Calculate how long the action took
            TimeSpan duration = DateTime.Now - startTime;
            bool success = context.Exception == null;

            // Print the result log
            Console.WriteLine("====== Activity Log — End ========");
            Console.WriteLine($"  Duration   : {duration.TotalMilliseconds:F2} ms");
            Console.WriteLine($"  Successful : {success}");
            Console.WriteLine("==================================");
        }

    }
}
