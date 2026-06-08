using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CarRentalApp.Data;
using CarRentalApp.Models;
using System.Threading.Tasks;

namespace CarRentalApp.Controllers
{
    public class CarsController : Controller
    {
        private readonly AppDbContext _context;

        public CarsController(AppDbContext context)
        {
            _context = context;
        }

        // 1. شاشة العرض (بنجيب كل تفاصيل السيارة من الجداول المرتبطة)
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var cars = _context.Cars
                .Include(c => c.Brand)
                .Include(c => c.Model)
                .Include(c => c.Year)
                .Include(c => c.FuelType);
            
            return View(await cars.ToListAsync());
        }

        // 2. فتح شاشة الإضافة (بنجهز 4 قوائم منسدلة)
        [HttpGet]
        public IActionResult Create()
        {
            ViewData["BrandId"] = new SelectList(_context.Brands, "Id", "Name");
            ViewData["ModelId"] = new SelectList(_context.Models, "Id", "Name");
            // لاحظ هون استخدمنا YearValue بدل Name
            ViewData["YearId"] = new SelectList(_context.Years, "Id", "YearValue"); 
            ViewData["FuelTypeId"] = new SelectList(_context.FuelTypes, "Id", "Name");
            
            return View();
        }

        // 3. حفظ السيارة الجديدة
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Car car)
        {
            // نتجاهل فحص العلاقات عشان ما نوقع بمشكلة الـ ModelState
            ModelState.Remove("Brand");
            ModelState.Remove("Model");
            ModelState.Remove("Year");
            ModelState.Remove("FuelType");

            if (ModelState.IsValid)
            {
                _context.Cars.Add(car);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            // في حال صار خطأ، بنرجع نبعث القوائم المنسدلة مرة ثانية
            ViewData["BrandId"] = new SelectList(_context.Brands, "Id", "Name", car.BrandId);
            ViewData["ModelId"] = new SelectList(_context.Models, "Id", "Name", car.ModelId);
            ViewData["YearId"] = new SelectList(_context.Years, "Id", "YearValue", car.YearId);
            ViewData["FuelTypeId"] = new SelectList(_context.FuelTypes, "Id", "Name", car.FuelTypeId);
            
            return View(car);
        }
    }
}