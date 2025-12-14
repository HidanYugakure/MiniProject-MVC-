using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniProject_MVC_.DAL;
using MiniProject_MVC_.Models;
using MiniProject_MVC_.ViewModel;

namespace MiniProject_MVC_.Controllers
{
    public class DetailsController : Controller
    {
        private readonly AppDbContext _context;

        public DetailsController(AppDbContext context)
        {
            _context = context;
        }


        public async Task<IActionResult> Index(int? id)
        {
            if (id is null || id < 1)
                return BadRequest();

            Product? product = await _context.Products
                .FirstOrDefaultAsync(p => p.Id == id);


            if (product is null)
            {
                return NotFound();
            }


            List<ProductImage> produtImages = await _context.ProductImages
                .Where(pi => !pi.IsDeleted && pi.ProductId == id)
                .ToListAsync();


            List<Product> products = await _context.Products
                .Where(p => p.CategoryId != product.CategoryId && p.Id != id)
                .Include(p => p.Category)
                .ToListAsync();

            DetailVM detailsVM = new DetailVM
            {
                Product = product,
                ProductImages = produtImages,
                RelatedProducts = products
            };


            return View(detailsVM);
        }
    }
}
