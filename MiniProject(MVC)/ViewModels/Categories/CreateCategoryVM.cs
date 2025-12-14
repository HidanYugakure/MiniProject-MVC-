using MiniProject_MVC_.Models;
namespace MiniProject_MVC_.ViewModels
{
    public class CreateCategoryVM
    {
        public string Name { get; set; }
        public IFormFile Photo { get; set; }
    }
}
