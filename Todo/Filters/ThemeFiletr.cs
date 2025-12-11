using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Todo.Filters
{
    public class ThemeFiletr : IActionFilter
    {


        public void OnActionExecuting(ActionExecutingContext context)
        {
             
            var i = context.Controller as Controller;
            
            if (i != null)
            {
                var theme = context.HttpContext.Request.Cookies["Theme"];
                if (!string.IsNullOrEmpty(theme))
                {
                    i.ViewData["Theme"] = theme;
                }
            }
            // throw new NotImplementedException();
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            //throw new NotImplementedException();
        }
    }
}
