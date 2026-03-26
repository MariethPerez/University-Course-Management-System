using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;

namespace UCMS.Filters
{
    public class FooterFilter : IResultFilter
    {
        // Runs BEFORE the view renders
        public void OnResultExecuting(ResultExecutingContext context)
        {
            // Check if the result is a view (not a redirect or JSON)
            if (context.Result is ViewResult viewResult)
            {
                // Every Razor view can now access ViewData["FooterMessage"]
                viewResult.ViewData["FooterMessage"] =
                    "Conestoga College - UCMS © 2026 – Confidential Academic System";

                Console.WriteLine("====== Footer Result Filter — result about to render ======");
            }
        }

        // Runs AFTER the view renders
        public void OnResultExecuted(ResultExecutedContext context)
        {
            Console.WriteLine("====== Footer Filter — view finished rendering ======");
            Console.WriteLine($"  Finished at : {DateTime.Now:HH:mm:ss.fff}");
            Console.WriteLine("====================================================");
        }

    }
}
