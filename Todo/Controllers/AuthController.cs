using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Security.Cryptography.X509Certificates;

namespace Todo.Controllers
{
    public class AuthController : Controller
    {
        public override void OnActionExecuted(ActionExecutedContext context)
        {
            base.OnActionExecuted(context);
            if (HttpContext.Session.GetString("IsConnected") == null)
            {
               // context.HttpContext.Response.Redirect("/User/Login");
               context.Result = new RedirectResult("/Users  /Login");

            }
        }
        
    }
}
