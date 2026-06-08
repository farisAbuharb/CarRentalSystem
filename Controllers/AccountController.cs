using Microsoft.AspNetCore.Mvc;
using CarRentalApp.ViewModels;

namespace CarRentalApp.Controllers
{
    public class AccountController : Controller
    {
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
            // هون بنشيك شو الصلاحية اللي اختارها المستخدم من الشاشة
            if (model.Role == "Admin")
            {
                // إذا اختار إدمن، بنحوله للوحة التحكم الخاصة فيه
                return RedirectToAction("Dashboard", "Admin"); 
            }
            else 
            {
                // إذا اختار كلاينت، بنحوله لصفحة تصفح السيارات
                return RedirectToAction("Browse", "Client"); 
            }
        }
    }
}