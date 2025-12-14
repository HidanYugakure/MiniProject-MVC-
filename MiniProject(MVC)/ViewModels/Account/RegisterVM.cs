using System.ComponentModel.DataAnnotations;

namespace MiniProject_MVC_.ViewModels.Account
{
    public class RegisterVM
    {
        [MinLength(4)]
        public string UserName { get; set; }
        
        [MinLength(3)]
        [MaxLength(50)]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }
        
        [MinLength(3)]
        [MaxLength(50)]
        public string Name { get; set; }

        [MinLength(4)]
        [MaxLength(50)]
        public string SurName { get; set; }
        
        [MinLength(8)]
        [MaxLength(50)]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Compare(nameof(Password))]
        public string ConfirmPassword { get; set; }
    }
}
