using MiniProject_MVC_.Models.Base;

namespace MiniProject_MVC_.Models
{
    public class ProductImage : BaseEntity
    {
        public bool? IsMain { get; set; }
        public string ImageUrl { get; set; }
        //Relations
        public int ProductId { get; set; }
        public Product Product { get; set; }
    }
}
