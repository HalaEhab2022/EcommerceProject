using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class BrandController : Controller
    {
        ApplicationDbContext _context = new();
        public IActionResult Index()
        {
            var brands = _context.Brands.AsNoTracking().AsQueryable();
            return View(brands.AsEnumerable());
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Brand brand)
        {
            _context.Brands.Add(brand);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var brand = _context.Brands.FirstOrDefault(e => e.Id == id);
            if(brand is null)
            {
                RedirectToAction("NotFoundPage","Home");
            }
            return View(brand);
        }

        [HttpPost]
        public IActionResult Edit(Brand brand)
        {
            _context.Brands.Update(brand);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            var brand = _context.Brands.FirstOrDefault(e => e.Id == id);
            if (brand is null)
            {
                return RedirectToAction("NotFoundPage", "Home");
            }
            else
            {
                _context.Brands.Remove(brand);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
        }


        

    }
}
