using Bilet9.DAL;
using Bilet9.Models;
using Bilet9.Utilities;
using Bilet9.ViewModels.ProductVM;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Bilet9.Areas.Admin.Controllers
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

        public IActionResult Index()
        {
            var product = _context.Products.Include(c => c.Category).ToList();
            ViewBag.Categories = _context.Categories.ToList();
            return View(product);
        }

        public IActionResult Create()
        {
            ViewBag.Categories = _context.Categories.ToList();

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateProductVM vM)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = _context.Categories.ToList();
                return View(vM);
            }

            if (vM.File.Length > 2 * 1024 * 1024)
            {
                ViewBag.Categories = _context.Categories.ToList();

                ModelState.AddModelError(string.Empty, "Image size is more than 2mb");
                return View(vM);
            }

            if (!vM.File.ContentType.Contains("image/"))
            {
                ViewBag.Categories = _context.Categories.ToList();

                ModelState.AddModelError(string.Empty, "File is not image");
                return View(vM);
            }
            ViewBag.Categories = _context.Categories.ToList();

            var image = await vM.File.SaveImage(_env, "Upload/Product");
            Category category = _context.Categories.FirstOrDefault(x => x.Id == vM.CategoryId);

            Product product = new()
            {
                Name = vM.Name,
                CategoryId = vM.CategoryId,
                Category = category,
                Image = image
            };

            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public IActionResult Update(int id)
        {
            var product = _context.Products.FirstOrDefault(x => x.Id == id);
            ViewBag.Categories = _context.Categories.ToList();

            UpdateProductVM vM = new UpdateProductVM()
            {
                Name = product.Name,
                CategoryId = product.CategoryId
            };
            return View(vM);
        }

        [HttpPost]
        public async Task<IActionResult> Update(UpdateProductVM vM)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = _context.Categories.ToList();
                return View(vM);
            }

            if (vM.File.Length > 2 * 1024 * 1024)
            {
                ViewBag.Categories = _context.Categories.ToList();

                ModelState.AddModelError(string.Empty, "Image size is more than 2mb");
                return View(vM);
            }

            if (!vM.File.ContentType.Contains("image/"))
            {
                ViewBag.Categories = _context.Categories.ToList();

                ModelState.AddModelError(string.Empty, "File is not image");
                return View(vM);
            }
            ViewBag.Categories = _context.Categories.ToList();

            var image = await vM.File.SaveImage(_env, "Upload/Product");
            Category category = _context.Categories.FirstOrDefault(x => x.Id == vM.CategoryId);

            Product existproduct = await _context.Products.FirstOrDefaultAsync(x => x.Id == vM.Id);
            existproduct.Name = vM.Name;
            existproduct.Image = image;
            existproduct.Category = category;
            existproduct.CategoryId = vM.CategoryId;

            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var product = _context.Products.FirstOrDefault(x => x.Id == id);
            _context.Remove(product);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
