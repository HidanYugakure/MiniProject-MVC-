using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniProject_MVC_.DAL;
using MiniProject_MVC_.Models;
using MiniProject_MVC_.ViewModels;
using MiniProject_MVC_.Helpers;  

namespace MiniProject_MVC_.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CategoryController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public CategoryController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        public async Task<IActionResult> Index()
        {

            var categoriesVM = await _context.Categories.Include(c => c.Products).Select(c => new GetCategoryVM
            {
                Id = c.Id,
                Name = c.Name,
                Image = c.ImageUrl,
                Products = c.Products.ToList()
            }).ToListAsync();
            return View(categoriesVM);

        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id is null || id < 1)
            {
                return BadRequest();
            }
            Category? existedCategory = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id);
            if (existedCategory is null)
            {
                return NotFound();
            }
            DetailsCategoryVM categoryVM = new()
            {
                Name = existedCategory.Name,
                Image = existedCategory.ImageUrl
            };
            return View(categoryVM);

        }
        public IActionResult Create()
        {
            //CreateCategoryVM categoryVM = new()
            //{

            //};
            return View(new CreateCategoryVM());
       }

        [HttpPost]
        public async Task<IActionResult> Create( CreateCategoryVM categoryVM)
        { 
            if (!ModelState.IsValid)
            {
                return View(categoryVM);
            }

            bool isExist = await _context.Categories.AnyAsync(c => c.Name.ToLower() == categoryVM.Name.ToLower());

            if (isExist)
            {
                ModelState.AddModelError("Name", "This category already exists");
                return View(categoryVM);
            }

            Category newCategory = new()
            {
                Name = categoryVM.Name,
                ImageUrl = categoryVM.Photo != null ? await FileOperation.SaveFileAsync(categoryVM.Photo, "assets/img") : null,
                CreatedAt = DateTime.UtcNow
            };

            _context.Categories.Add(newCategory);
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

            Category? existedCategory = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id);
            if (existedCategory is null)
            {
                return NotFound();
            }

            UpdateCategoryVM categoryVM = new()
            {
                Name = existedCategory.Name,
                Image = existedCategory.ImageUrl
            };
            return View(categoryVM);
        }

        [HttpPost]
        public async Task<IActionResult> Update(int? id, UpdateCategoryVM categoryVM)
        {
            if (id is null || id < 1)
            {
                return BadRequest();
            }
            Category? existedCategory = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id);
            if (existedCategory is null)
            {
                return NotFound();
            }
            if (!ModelState.IsValid)
            {
                return View(categoryVM);
            }
            bool isExist = await _context.Categories.AnyAsync(c => c.Name.ToLower() == categoryVM.Name.ToLower() && c.Id != id);
            if (isExist)
            {
                ModelState.AddModelError("Name", "This category already exists");
                return View(categoryVM);
            }
            existedCategory.Name = categoryVM.Name;
            if (categoryVM.Photo != null)
            {
                FileOperation.DeleteImageIsExists(existedCategory.ImageUrl,_env);
                existedCategory.ImageUrl = await FileOperation.SaveFileAsync(categoryVM.Photo, "assets/img");
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null || id < 1)
            {
                return BadRequest();
            }
            Category? existedCategory = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id);
            if (existedCategory is null)
            {
                return NotFound();
            }
            FileOperation.DeleteImageIsExists(existedCategory.ImageUrl,_env);
            _context.Categories.Remove(existedCategory);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }      

    }

}

