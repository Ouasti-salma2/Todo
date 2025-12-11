using Todo.ViewModels;
using Todo.Models;


namespace Todo.Mappers
{
    public class TodoMapper
    {
        public  static Todoo GetTodoFromTodoAddVM(TodoAddVm vm)
        {
            Todoo todo = new Todoo();
            {
                todo.Libelle = vm.Libelle;
                todo.Description = vm.Description;
                todo.State = vm.State;
                todo.Datelimite = vm.Datelimite;
            };
            return todo;
        }


    }
}
