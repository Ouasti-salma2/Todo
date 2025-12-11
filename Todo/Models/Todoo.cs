using System.ComponentModel.DataAnnotations;
using Todo.Enums;
using Todo.ViewModels;

namespace Todo.Models
{
    public class Todoo
    {
        public String Libelle { get; set; }
        
        public string Description { get; set; }
        
        public State State { get; set; }

        
        public DateTime Datelimite { get; set; }
    }

  
    }
