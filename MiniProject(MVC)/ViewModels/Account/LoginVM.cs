using System.ComponentModel.DataAnnotations;

namespace MiniProject_MVC_.ViewModels.Account
{
    public class LoginVM
    {
        [MinLength(3)]
        [MaxLength(158)]
        public string UserNameOrEmail { get; set; }
        [DataType(DataType.Password)]
        public string Password { get; set; }
        public bool IsPersistant { get; set; }
    }
}
