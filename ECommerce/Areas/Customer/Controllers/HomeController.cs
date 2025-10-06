using System.Diagnostics;
using ECommerce.Models;
using ECommerce.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private ApplicationDbContext _context = new();

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index(FilterProductVM filterProductVM, int page=1)
        {
            const decimal discount = 50;
            var products = _context.Products/*.AsNoTracking()*/.Include(e=> e.Hala).AsQueryable();

            if(filterProductVM.name is not null)
            {
                products = products.Where(e => e.Name.Contains(filterProductVM.name));
                ViewBag.name = filterProductVM.name;
            }
            if(filterProductVM.minPrice is not null)
            {
                products = products.Where(e => e.Price - e.Price * e.Discount / 100 > filterProductVM.minPrice);
                ViewBag.minPrice = filterProductVM.minPrice;
            }
            if(filterProductVM.halaId is not null)
            {
                products = products.Where(e => e.HalaId == filterProductVM.halaId);
                ViewBag.halaId = filterProductVM.halaId;

            }
            if (filterProductVM.brandId is not null)
            {
                products = products.Where(e => e.BrandId == filterProductVM.brandId);
                ViewBag.brandId = filterProductVM.brandId;

            }
            if (filterProductVM.isHot)
            {
                products = products.Where(e=> e.Discount >= discount);
                ViewBag.isHot = filterProductVM.isHot;

            }

            var halas = _context.Halas.AsQueryable();
            //ViewData["halas"] = halas.AsEnumerable();
            ViewBag.halas = halas.AsEnumerable();

            var brands = _context.Brands.AsQueryable();
            ViewData["brands"] = brands.AsEnumerable();


            products = products.Skip((page-1)*8).Take(8);

            return View(products.AsEnumerable());
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public ViewResult Welcome()
        {
            return View();
        }

        public ViewResult PersonalInfo(int id)
        {
            List<Person> persons = new List<Person>();
            persons.AddRange(new()
            {
                Id = 1,
                Name = "hala",
                Address = "Cairo",
                Salary = 2000
            }
            , new()
            {
                Id = 2,
                Name = "menna",
                Address = "giza",
                Salary = 3000
            }
            );


            var personsInDB = persons.AsQueryable();
            var totalPersons = persons.Count();

             personsInDB = personsInDB.Where(e => e.Id == id);

            return View(new PersonVM
            {
               persons= personsInDB.ToList(),
                totalPersons= totalPersons
            });
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
