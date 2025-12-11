using System.ComponentModel.DataAnnotations;
using Todo.Enums;
using Todo.Models;

namespace Todo.ViewModels
{
    public class TodoAddVm
    {
        [Required(ErrorMessage = "Le libellé est obligatoire")]
        public string Libelle { get; set; }
        [Required(ErrorMessage = "La description est obligatoire")]
        public string Description { get;set; }
        [Required(ErrorMessage = "Le State est obligatoire")]
        public State State { get; set; }
        
        [DataType( DataType.Date)]
        [Required(ErrorMessage = "La Date limite est obligatoire")]
        public DateTime Datelimite { get; set; }
    }
}
