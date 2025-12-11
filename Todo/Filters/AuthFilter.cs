using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Todo.Filters
{
    public class AuthFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            base.OnActionExecuting(context);
            if (context.HttpContext.Session.GetString("IsConnected") == null)
            {
                // context.HttpContext.Response.Redirect("/User/Login");
                context.Result = new RedirectResult("/Users/Login");

            }

        }
    }
}
