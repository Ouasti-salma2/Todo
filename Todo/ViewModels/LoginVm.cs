using System.ComponentModel.DataAnnotations;

namespace Todo.ViewModels
{
    public class LoginVm
    {
        [Required(ErrorMessage = "le login est obligatoire")]
        public string Login { get; set; }

        [Required(ErrorMessage ="le Password est obligatoire")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

    }
}
