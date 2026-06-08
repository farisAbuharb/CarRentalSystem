using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CarRentalApp.Data;
using CarRentalApp.Models; // تأكد من وجود هذا السطر

public class AdminController : Controller
{
    private readonly AppDbContext _context;
    public AdminController(AppDbContext context) => _context = context;

    public async Task<IActionResult> Dashboard(string tab = "cars")
    {
        ViewData["BrandId"] = new SelectList(await _context.Brands.ToListAsync(), "Id", "Name");
        ViewData["ModelId"] = new SelectList(await _context.Models.ToListAsync(), "Id", "Name");
        ViewData["YearId"] = new SelectList(await _context.Years.ToListAsync(), "Id", "YearValue");
        ViewData["FuelTypeId"] = new SelectList(await _context.FuelTypes.ToListAsync(), "Id", "Name");
        


        var model = new AdminDashboardViewModel {
            Cars = await _context.Cars.Include(c => c.Brand).Include(c => c.Year).ToListAsync(),
            Bookings = await _context.Bookings.Include(b => b.Car).Include(b => b.Client).ToListAsync(),
            ActiveTab = tab?.ToLower() == "rentals" ? "rentals" : "cars"
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddCar(Car car)
    {
        ModelState.Remove("Brand");
        ModelState.Remove("Model");
        ModelState.Remove("Year");
        ModelState.Remove("FuelType");

        if (ModelState.IsValid)
        {
            _context.Cars.Add(car);
            await _context.SaveChangesAsync();
            return RedirectToAction("Dashboard", new { tab = "cars" });
        }

        return RedirectToAction("Dashboard", new { tab = "cars" });
    }
    
}