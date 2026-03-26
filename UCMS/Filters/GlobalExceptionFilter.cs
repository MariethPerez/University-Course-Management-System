using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace UCMS.Filters
{
    public class GlobalExceptionFilter : IExceptionFilter
    {
        // ITempDataDictionaryFactory lets us access TempData from inside a filter
        private readonly ITempDataDictionaryFactory _tempDataFactory;

        public GlobalExceptionFilter(ITempDataDictionaryFactory tempDataFactory)
        {
            _tempDataFactory = tempDataFactory;
        }

        // Runs ONLY when an unhandled exception occurs
        public void OnException(ExceptionContext context)
        {
            // Log the exception details to the console
            Console.WriteLine("====== GLOBAL EXCEPTION FILTER ======");
            Console.WriteLine($"  Error    : {context.Exception.Message}");
            Console.WriteLine($"  Source   : {context.Exception.Source}");
            Console.WriteLine($"  Time     : {DateTime.Now:HH:mm:ss.fff}");
            Console.WriteLine("=====================================");

            // Get TempData so we can pass a message to the Error view
            var tempData = _tempDataFactory.GetTempData(context.HttpContext);

            // Store a friendly message — the Error view will display this
            tempData["ErrorMessage"] =
                "Something went wrong while processing your request. Please try again later.";

            context.Result = new RedirectToActionResult("Error", "Home", null);
            context.ExceptionHandled = true;
        }
    }
}
