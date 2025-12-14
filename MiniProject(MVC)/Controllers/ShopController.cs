using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniProject_MVC_.DAL;
using MiniProject_MVC_.Models;

namespace MiniProject_MVC_.Controllers
{
    public class ShopController : Controller
    {
        private readonly AppDbContext _context;

        public ShopController(AppDbContext context)
        {
            _context = context; // Dependency Injection yaratma isi ucun
        }
        public async Task<IActionResult> Index()
        {
           
            List<Product> products = await _context.Products
                .Where(c => !c.IsDeleted)
                .ToListAsync();

            var homeVM = new ViewModel.HomeVM
            {
                Products = products
            };

            return View(homeVM);
        }
    }
}

