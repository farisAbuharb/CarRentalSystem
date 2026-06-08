using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CarRentalApp.Data;
using CarRentalApp.Models;
using System.Threading.Tasks;

namespace CarRentalApp.Controllers
{
    public class ModelsController : Controller
    {
        private readonly AppDbContext _context;

        public ModelsController(AppDbContext context)
        {
            _context = context;
        }

        // 1. العرض (مع جلب اسم الشركة)
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var carModels = _context.Models.Include(m => m.Brand);
            return View(await carModels.ToListAsync());
        }

        // 2. الإضافة (إرسال قائمة الشركات للواجهة)
        [HttpGet]
        public IActionResult Create()
        {
            ViewData["BrandId"] = new SelectList(_context.Brands, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Model carModel)
        {
            // التعديل: إخبار النظام بتجاهل فحص الـ Brand لأنه غير قادم من الفورم
            ModelState.Remove("Brand");

            if (ModelState.IsValid)
            {
                _context.Models.Add(carModel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["BrandId"] = new SelectList(_context.Brands, "Id", "Name", carModel.BrandId);
            return View(carModel);
        }
        // 4. فتح صفحة التعديل
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var carModel = await _context.Models.FindAsync(id);
            if (carModel == null) return NotFound();
            
            // نبعث قائمة الشركات عشان القائمة المنسدلة، ونحدد الشركة الحالية للموديل عشان تطلع جاهزة
            ViewData["BrandId"] = new SelectList(_context.Brands, "Id", "Name", carModel.BrandId);
            return View(carModel);
        }

        // 5. حفظ التعديلات
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Model carModel)
        {
            if (id != carModel.Id) return NotFound();

            // نتجاهل فحص الـ Brand لأنه مش جاي من الفورم
            ModelState.Remove("Brand");

            if (ModelState.IsValid)
            {
                _context.Update(carModel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["BrandId"] = new SelectList(_context.Brands, "Id", "Name", carModel.BrandId);
            return View(carModel);
        }
        // 3. الحذف
        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var carModel = await _context.Models
                .Include(m => m.Brand)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (carModel == null) return NotFound();
            return View(carModel);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var carModel = await _context.Models.FindAsync(id);
            if (carModel != null)
            {
                _context.Models.Remove(carModel);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}