using Microsoft.AspNetCore.Mvc;

namespace Todo.Controllers
{
    public class ThemeController : Controller
    {
      

        public IActionResult Theme(string mode)
        {
            string Theme;

            if (mode == "dark")
            {
                Theme = "dark-theme";
            }
            else
            {
                Theme = "light-theme";
            }

            Response.Cookies.Append("theme", Theme);
            //redirige vers la page précédente(referer)
            return Redirect(Request.Headers["Referer"].ToString());

        }
    }
}
