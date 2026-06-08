using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CarRentalApp.Data;
using CarRentalApp.Models;
using System.Threading.Tasks;

namespace CarRentalApp.Controllers
{
    public class BrandsController : Controller
    {
        private readonly AppDbContext _context;

        // حقن قاعدة البيانات (Dependency Injection)
        public BrandsController(AppDbContext context)
        {
            _context = context;
        }

        // 1. الأكشن الخاص بعرض كل العلامات التجارية
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var brands = await _context.Brands.ToListAsync();
            return View(brands);
        }

        // 2. الأكشن الخاص بفتح صفحة إضافة علامة جديدة
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // 3. الأكشن الخاص بحفظ البيانات اللي بتيجي من الفورم
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Brand brand)
        {
            if (ModelState.IsValid)
            {
                _context.Brands.Add(brand);
                await _context.SaveChangesAsync();
                
                // بعد الحفظ، ارجع لصفحة العرض الرئيسية
                return RedirectToAction(nameof(Index)); 
            }
            return View(brand);
        }
        // 4. الأكشن الخاص بفتح صفحة التعديل
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var brand = await _context.Brands.FindAsync(id);
            if (brand == null) return NotFound();
            return View(brand);
        }

        // 5. الأكشن الخاص بحفظ التعديل
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Brand brand)
        {
            if (id != brand.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(brand);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(brand);
        }

        // 6. الأكشن الخاص بفتح صفحة الحذف
        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var brand = await _context.Brands.FirstOrDefaultAsync(m => m.Id == id);
            if (brand == null) return NotFound();
            return View(brand);
        }

        // 7. الأكشن الخاص بتأكيد الحذف
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var brand = await _context.Brands.FindAsync(id);
            if (brand != null)
            {
                _context.Brands.Remove(brand);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}