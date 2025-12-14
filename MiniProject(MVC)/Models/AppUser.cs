using Microsoft.AspNetCore.Identity;

namespace MiniProject_MVC_.Models
{
    public class AppUser:IdentityUser
    {
        public string Name { get; set; }
        public string Surname { get; set; }
    }
}
