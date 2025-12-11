using Microsoft.AspNetCore.Mvc;
using Todo.ViewModels;
using Todo.Models;
using Todo.Mappers;
using Todo.Services;
using Todo.Filters;
using System.Text.Json;

namespace Todo.Controllers
{
    [ServiceFilter(typeof(AuthFilter))]
    [ServiceFilter(typeof(ThemeFiletr))]
    [ServiceFilter(typeof(JournalisationFilter))]

    public class TodosController : Controller
    {
        private readonly ISessionManagerService session;

        public TodosController(ISessionManagerService session)
        {
            this.session = session;
        }

       
        public IActionResult Index()
        {
            List<Todoo> list = session.Get<List<Todoo>>("todos", HttpContext) ?? new List<Todoo>();
            ViewBag.count = list.Count;
            //return View(list);
            

            string DataList = HttpContext.Session.GetString("todos");

            if (DataList==null)
            {
                list = new List<Todoo>();
            }
            else
            {
                list = JsonSerializer.Deserialize<List<Todoo>>(DataList);
            }

            return View(list);




        }
      

        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        [AuthFilter]
        public IActionResult Add(TodoAddVm Vm)
        {
            if (!ModelState.IsValid)
            {
                return View(Vm);
            }

            List<Todoo> list;

            if (HttpContext.Session.GetString("todos") == null)
            {
                list = new List<Todoo>();
            }
            else
            {
                list = session.Get<List<Todoo>>("todos", HttpContext);
            }

            Todoo todo = TodoMapper.GetTodoFromTodoAddVM(Vm);

            list.Add(todo);

            session.Add("todos", list, HttpContext);

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(string libelle)
        {
            // recuperation session
            string DataList = HttpContext.Session.GetString("todos");

            //on verif si session vide 
            if (DataList==null)
                return RedirectToAction(nameof(Index));


            List<Todoo> list = JsonSerializer.Deserialize<List<Todoo>>(DataList);

            //cherchertodo  partir de libelle
            Todoo todo = list.FirstOrDefault(i => i.Libelle == libelle);


            if (todo != null)
            {
                list.Remove(todo);
            }


            //enregistrer la nouvelle todo dans session
            HttpContext.Session.SetString("todos", JsonSerializer.Serialize(list));


            return RedirectToAction(nameof(Index));
        }
    }
}
