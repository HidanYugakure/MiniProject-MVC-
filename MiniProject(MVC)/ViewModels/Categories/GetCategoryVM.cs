using MiniProject_MVC_.Models;
namespace MiniProject_MVC_.ViewModels
{
    public class GetCategoryVM
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Image { get; set; }
        
        public List<Product>? Products { get; set; }
    }
}
