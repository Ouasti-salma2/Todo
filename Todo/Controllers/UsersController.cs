using Microsoft.AspNetCore.Mvc;
using Todo.ViewModels;

namespace Todo.Controllers
{
    public class UsersController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Login(LoginVm vm)
        {
            if(!ModelState.IsValid)
            {
                return View();
            }
            if(vm.Login == "admin" && vm.Password == "admin")
            {
                HttpContext.Session.SetString("IsConnected", "true");
                return RedirectToAction("add", "Todos");

            }
            return View();
        }
    }
}
