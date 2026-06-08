using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CarRentalApp.Data;
using CarRentalApp.Models;
using System.Threading.Tasks;

namespace CarRentalApp.Controllers
{
    public class FuelTypesController : Controller
    {
        private readonly AppDbContext _context;

        public FuelTypesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            return View(await _context.FuelTypes.ToListAsync());
        }

        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(FuelType fuelType)
        {
            if (ModelState.IsValid)
            {
                _context.FuelTypes.Add(fuelType);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(fuelType);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var fuelType = await _context.FuelTypes.FindAsync(id);
            if (fuelType == null) return NotFound();
            return View(fuelType);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, FuelType fuelType)
        {
            if (id != fuelType.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(fuelType);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(fuelType);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var fuelType = await _context.FuelTypes.FirstOrDefaultAsync(m => m.Id == id);
            if (fuelType == null) return NotFound();
            return View(fuelType);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var fuelType = await _context.FuelTypes.FindAsync(id);
            if (fuelType != null)
            {
                _context.FuelTypes.Remove(fuelType);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}