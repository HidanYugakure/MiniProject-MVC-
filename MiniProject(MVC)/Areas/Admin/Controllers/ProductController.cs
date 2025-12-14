using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniProject_MVC_.DAL;
using MiniProject_MVC_.Helpers;
using MiniProject_MVC_.Migrations;
using MiniProject_MVC_.Models;
using MiniProject_MVC_.ViewModel.Products;
using MiniProject_MVC_.ViewModels;
using Category = MiniProject_MVC_.Models.Category;
using Product = MiniProject_MVC_.Models.Product;

namespace MiniProject_MVC_.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public ProductController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        public async Task<IActionResult> Index()
        {
            var productsVms = await _context.Products
                .Select(p => new GetAdminProductVM
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price,
                    Image = p.ImageUrl,
                    CategoryName = p.Category.Name,
                    CategoryId = p.Category.Id
                }).ToListAsync();
            return View(productsVms);

        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id is null || id < 1)
            {
                return BadRequest();
            }
            var productVM = await _context.Products
                .Where(p => p.Id == id)
                .Select(p => new GetAdminProductVM
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price,
                    Image = p.ImageUrl,
                    CategoryName = p.Category.Name,
                    CategoryId = p.Category.Id
                }).FirstOrDefaultAsync();
            if (productVM is null)
            {
                return NotFound();
            }
            return View(productVM);
        }

        public async Task<IActionResult> Create()
        {
            List<Category> categories = await _context.Categories.Include(c => c.Products).Select(c => new Category
            {
                Id = c.Id,
                Name = c.Name
            }).ToListAsync();


            CreateProductVM productVM = new()
            {
                Categories = categories
            };

            return View(productVM);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateProductVM productVM)
        {
            productVM.Categories = await _context.Categories.ToListAsync();

            //if (!ModelState.IsValid)
            //{ /bax sonra sebeb nedi)
            //    return View(productVM);
            //}
            if (productVM.Name is null)
            {
                ModelState.AddModelError("Name", "Name is required");
                return View(productVM);
            }
            bool isExist = await _context.Products.AnyAsync(p => p.Name.ToLower() == productVM.Name.ToLower());
            if (isExist)
            {
                ModelState.AddModelError("Name", "This product already exists");
                return View(productVM);
            }
            if (productVM.Photo is null)
            {
                ModelState.AddModelError("Photo", "Photo is required");
                return View(productVM);
            }


            Product newProduct = new()
            {
                Name = productVM.Name,
                Price = productVM.Price,
                ImageUrl = productVM.Photo != null ? await FileOperation.SaveFileAsync(productVM.Photo, "assets/img") : null,
                CategoryId = productVM.CategoryId,
                Description = productVM.Description,
                CreatedAt = DateTime.Now
            };

            _context.Products.Add(newProduct);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Update(int? id)
        {
            if (id is null || id < 1)
            {
                return BadRequest();
            }

            Product? existedProduct = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);

            if (existedProduct is null)
            {
                return NotFound();
            }
            UpdateProductVM productVM = new()
            {
                Name = existedProduct.Name,
                Price = existedProduct.Price,
                Description = existedProduct.Description,
                CategoryId = existedProduct.CategoryId,
                Image = existedProduct.ImageUrl,
                Categories = await _context.Categories.ToListAsync()
            };

            return View(productVM);
        }

        [HttpPost]
        public async Task<IActionResult> Update(int? id, UpdateProductVM productVM)
        {
            if (id is null || id < 1)
            {
                return BadRequest();
            }

            Product? existedProduct = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);

            if (existedProduct is null)
            {
                return NotFound();
            }

            productVM.Categories = await _context.Categories.ToListAsync();

            if (!ModelState.IsValid)
            {
                return View(productVM);
            }

            bool isExist = await _context.Products.AnyAsync(p => p.Name.ToLower() == productVM.Name.ToLower() && p.Id != id);

            if (isExist)
            {
                ModelState.AddModelError("Name", "This product already exists");
                return View(productVM);
            }
            existedProduct.Name = productVM.Name;
            existedProduct.Price = productVM.Price.Value;
            existedProduct.Description = productVM.Description;
            existedProduct.CategoryId = productVM.CategoryId.Value;
            if (productVM.Photo != null)
            {
                FileOperation.DeleteImageIsExists(existedProduct.ImageUrl, _env);
                existedProduct.ImageUrl = await FileOperation.SaveFileAsync(productVM.Photo, "assets/img");
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null || id < 1)
            {
                return BadRequest();
            }
            Product? existedProduct = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);
            if (existedProduct is null)
            {
                return NotFound();
            }
            FileOperation.DeleteImageIsExists(existedProduct.ImageUrl, _env);
            _context.Products.Remove(existedProduct);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
