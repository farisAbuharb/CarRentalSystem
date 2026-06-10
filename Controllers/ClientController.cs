using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CarRentalApp.Data;
using System.Linq;
using System.Threading.Tasks;
using CarRentalApp.Models; // تأكد أن هذا السطر موجود
using CarRentalApp.Models.Enums;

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
            var currentUserId = HttpContext.Session.GetString("CurrentUserId");

            if (string.IsNullOrWhiteSpace(currentUserId) || !Guid.TryParse(currentUserId, out var clientId))
            {
                return RedirectToAction("Login", "Account");
            }

            var car = await _context.Cars
                .Include(c => c.Brand)
                .Include(c => c.Model)
                .FirstOrDefaultAsync(c => c.Id == booking.CarId);

            if (car == null)
            {
                return RedirectToAction(nameof(Browse));
            }

            var startDate = booking.StartDate.Date;
            var endDate = booking.EndDate.Date < startDate ? startDate : booking.EndDate.Date;
            var numberOfDays = Math.Max(1, (endDate - startDate).Days + 1);

            booking.StartDate = startDate;
            booking.EndDate = endDate;
            booking.TotalPrice = numberOfDays * car.PricePerDay;
            booking.Status = BookingStatus.Active;
            booking.ClientId = clientId;

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(MyRentals));
        }

        [HttpGet]
        public async Task<IActionResult> MyRentals()
        {
            var currentUserId = HttpContext.Session.GetString("CurrentUserId");

            if (string.IsNullOrWhiteSpace(currentUserId) || !Guid.TryParse(currentUserId, out var clientId))
            {
                return RedirectToAction("Login", "Account");
            }

            var myBookings = await _context.Bookings
                .Include(b => b.Car)
                .ThenInclude(c => c.Brand)
                .Include(b => b.Car)
                .ThenInclude(c => c.Model)
                .Where(b => b.ClientId == clientId)
                .OrderByDescending(b => b.StartDate)
                .ToListAsync();

            return View(myBookings);
        }
        // دالة عرض السيارات للكلاينت
        [HttpGet]
        public async Task<IActionResult> Browse(string? searchTerm, string? carType, string? priceRange)
        {
            var query = _context.Cars
                .Include(c => c.Brand)
                .Include(c => c.Model)
                .Include(c => c.Year)
                .Include(c => c.FuelType)
                .Where(c => c.Status == "Available")
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var normalizedSearch = searchTerm.Trim().ToLower();

                query = query.Where(c =>
                    (c.Name != null && c.Name.ToLower().Contains(normalizedSearch)) ||
                    (c.Brand != null && c.Brand.Name != null && c.Brand.Name.ToLower().Contains(normalizedSearch)) ||
                    (c.Model != null && c.Model.Name != null && c.Model.Name.ToLower().Contains(normalizedSearch)));
            }

            if (!string.IsNullOrWhiteSpace(carType) && !carType.Equals("all", System.StringComparison.OrdinalIgnoreCase))
            {
                var normalizedCarType = carType.Trim().ToLower();
                query = query.Where(c => c.CarType != null && c.CarType.ToLower() == normalizedCarType);
            }

            if (!string.IsNullOrWhiteSpace(priceRange) && !priceRange.Equals("all", System.StringComparison.OrdinalIgnoreCase))
            {
                switch (priceRange.Trim().ToLower())
                {
                    case "budget":
                        query = query.Where(c => c.PricePerDay < 60);
                        break;
                    case "mid":
                        query = query.Where(c => c.PricePerDay >= 60 && c.PricePerDay <= 120);
                        break;
                    case "premium":
                        query = query.Where(c => c.PricePerDay > 120);
                        break;
                }
            }

            ViewBag.SearchTerm = searchTerm;
            ViewBag.SelectedCarType = carType ?? "all";
            ViewBag.SelectedPriceRange = priceRange ?? "all";
            ViewBag.CarTypeOptions = new List<SelectListItem>
            {
                new SelectListItem { Text = "All Types", Value = "all" },
                new SelectListItem { Text = "Sedan", Value = "sedan" },
                new SelectListItem { Text = "SUV", Value = "suv" },
                new SelectListItem { Text = "Sports", Value = "sports" },
                new SelectListItem { Text = "Luxury", Value = "luxury" },
                new SelectListItem { Text = "Economy", Value = "economy" }
            };
            ViewBag.PriceRangeOptions = new List<SelectListItem>
            {
                new SelectListItem { Text = "All Prices", Value = "all" },
                new SelectListItem { Text = "Budget (< $60/day)", Value = "budget" },
                new SelectListItem { Text = "Mid-range ($60-$120/day)", Value = "mid" },
                new SelectListItem { Text = "Premium ($120+/day)", Value = "premium" }
            };

            var availableCars = await query
                .OrderBy(c => c.PricePerDay)
                .ThenBy(c => c.Name)
                .ToListAsync();

            return View(availableCars);
        }
    }
}