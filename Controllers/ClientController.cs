using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CarRentalApp.Data;
using System.Linq;
using System.Threading.Tasks;
using CarRentalApp.Models; // تأكد أن هذا السطر موجود

namespace CarRentalApp.Controllers
{
    public class ClientController : Controller
    {
        private readonly AppDbContext _context;

        public ClientController(AppDbContext context)
        {
            _context = context;
        }
        [HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> ConfirmBooking(Booking booking)
{
    // بنحط حالة الحجز الافتراضية "Pending" أو "Confirmed"
    booking.Status = 0; // 0 يعني Pending مثلاً

    // يفضل هون تجيب الـ UserId تبع المستخدم الحالي من الـ Identity
    // مؤقتاً ممكن تحط Guid.NewGuid() لو لسا ما ربطنا الـ Identity بالكامل
    booking.ClientId = Guid.NewGuid(); 

    _context.Bookings.Add(booking);
    await _context.SaveChangesAsync();

    return RedirectToAction("MyRentals");
}
[HttpGet]
public async Task<IActionResult> MyRentals()
{
    // حذفنا التعليق اللي كان مسبب المشكلة وحطينا Guid.Empty مؤقتاً
    var myBookings = await _context.Bookings
        .Include(b => b.Car)
        .ThenInclude(c => c.Brand)
        .Include(b => b.Car)
        .ThenInclude(c => c.Model)
        .Where(b => b.ClientId != Guid.Empty) 
        .ToListAsync();

    return View(myBookings);
}
        // دالة عرض السيارات للكلاينت
        [HttpGet]
        public async Task<IActionResult> Browse()
{
    // تجهيز خيارات الفلتر
    ViewBag.CarTypes = new List<string> { "Sedan", "SUV", "Luxury", "Sports", "Economy" };
    ViewBag.PriceRanges = new List<string> { "Under $50", "$50 - $100", "Above $100" };

    var availableCars = await _context.Cars
        .Include(c => c.Brand).Include(c => c.Model).Include(c => c.Year).Include(c => c.FuelType)
        .Where(c => c.Status == "Available")
        .ToListAsync();

    return View(availableCars);
}
    }
}