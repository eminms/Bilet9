using Bilet9.DAL;
using Bilet9.Models;
using Microsoft.AspNetCore.Mvc;

namespace Bilet9.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CategoryController : Controller
    {
        private readonly IWebHostEnvironment _env;
        private readonly AppDbContext _context;
        public CategoryController(IWebHostEnvironment env, AppDbContext context)
        {
            _env = env;
            _context = context;
        }

        public IActionResult Index()
        {
            var category = _context.Categories.ToList();
            return View(category);
        }
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Category category)
        {
            if (category == null)
            {
                ModelState.AddModelError(string.Empty, "Category is null");
                return View();
            }
            Category category1 = new()
            {
                Name = category.Name
            };
            await _context.AddAsync(category1);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        public IActionResult Update(int id)
        {
            var category = _context.Categories.FirstOrDefault(x => x.Id == id);
            return View(category);
        }

        [HttpPost]
        public async Task<IActionResult> Update(Category category)
        {
            if (category == null)
            {
                ModelState.AddModelError(string.Empty, "Category is null");
                return View();
            }

            Category existcategory = _context.Categories.FirstOrDefault(x => x.Id == category.Id);
            existcategory.Name = category.Name;
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var category = _context.Categories.FirstOrDefault(c => c.Id == id);
            _context.Remove(category);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
