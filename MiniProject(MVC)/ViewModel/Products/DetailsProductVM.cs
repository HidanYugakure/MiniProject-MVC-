using MiniProject_MVC_.Models;
using System.ComponentModel.DataAnnotations;

namespace MiniProject_MVC_.ViewModel.Products
{
    public class DetailsProductVM
    {
        public string Name { get; set; }
        [Required]
        [Range(0.01D, (double)decimal.MaxValue,
        ErrorMessage = "Invalid value. Enter a number greater than zero.")]
        public decimal? Price { get; set; }
        public string Description { get; set; }
        public IFormFile? Photo { get; set; }
        [Required]
        public int? CategoryId { get; set; }
        public List<Category>? Categories { get; set; }
        public string Image { get; set; }
    }
}

