
using MiniProject_MVC_.Models;

namespace MiniProject_MVC_.ViewModel
{
    public class DetailVM
    {
        public Product Product { get; set; }

        public List<Models.ProductImage> ProductImages { get; set; }
        public List<Models.Product> RelatedProducts { get; set; }
    }
}
