using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CarRentalApp.Data;
using CarRentalApp.ViewModels;
using CarRentalApp.Models;

namespace CarRentalApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        // دالة فتح الشاشة
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // دالة استقبال البيانات لما يكبس Sign In (رح نبرمج منطق التحقق لاحقاً)
        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // هون بنشيك شو الصلاحية اللي اختارها المستخدم من الشاشة
            if (model.Role == "Admin")
            {
                HttpContext.Session.SetString("CurrentRole", "Admin");
                // إذا اختار إدمن، بنحوله للوحة التحكم الخاصة فيه
                return RedirectToAction("Dashboard", "Admin"); 
            }

            var existingClient = _context.Users.FirstOrDefault(user => user.Email == model.Email);

            if (existingClient == null)
            {
                existingClient = new User
                {
                    Email = model.Email,
                    FullName = model.Email.Split('@')[0],
                    PasswordHash = model.Password
                };

                _context.Users.Add(existingClient);
                _context.SaveChanges();
            }

            HttpContext.Session.SetString("CurrentRole", "Client");
            HttpContext.Session.SetString("CurrentUserId", existingClient.Id.ToString());
            HttpContext.Session.SetString("CurrentUserEmail", existingClient.Email);

            // إذا اختار كلاينت، بنحوله لصفحة تصفح السيارات
            return RedirectToAction("Browse", "Client"); 
        }
    }
}