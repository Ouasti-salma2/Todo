using Microsoft.AspNetCore.Mvc.Filters;

namespace Todo.Filters
{
    public class JournalisationFilter : IActionFilter
    {
       

        public void OnActionExecuting(ActionExecutingContext context)
        {
            var controllerName = context.Controller.GetType().Name;
            var actionName = context.ActionDescriptor.RouteValues["action"];

            var user = context.HttpContext.Session.GetString("auth") ?? "pas authentification";

            var dateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            var logLine = $"{dateTime} – {user} – {controllerName} – {actionName}";

            File.AppendAllText("fichier.txt", logLine + System.Environment.NewLine);
        }
        //throw new NotImplementedException();
        public void OnActionExecuted(ActionExecutedContext context)
        {
            //throw new NotImplementedException();
        }
    }
}

