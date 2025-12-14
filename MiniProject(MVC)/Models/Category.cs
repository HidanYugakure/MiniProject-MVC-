using MiniProject_MVC_.Models.Base;

namespace MiniProject_MVC_.Models
{
    public class Category:BaseEntity
    {
        public string Name { get; set; }
        public string ImageUrl { get; set; }
        public List<Product>? Products { get; set; }
    }
}
