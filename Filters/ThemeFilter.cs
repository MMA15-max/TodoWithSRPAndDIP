using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace TodoWithSRPAndDIP.Filters
{
    public class ThemeFilter : Attribute, IActionFilter
    {
        public void OnActionExecuting(ActionExecutingContext context)
        {
            var theme = context.HttpContext.Request.Cookies["Theme"];
            if (string.IsNullOrEmpty(theme))
            {
                theme = "light";
                context.HttpContext.Response.Cookies.Append("Theme", theme);
            }

            if (context.Controller is Controller controller)
            {
                controller.ViewData["Theme"] = theme;
            }
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            // Ne rien faire
        }
    }
}
