using System.ComponentModel.DataAnnotations;

namespace CarRentalApp.Models
{
    public class Car
    {
        public int Id { get; set; }

        // --- الحقول الجديدة للديزاين ---
        public string? Name { get; set; }           // اسم السيارة
        public string? CarType { get; set; }        // الفئة: Sedan, SUV, Luxury
        public int Seats { get; set; }              // عدد المقاعد
        public string? Transmission { get; set; }   // الجير: Automatic, Manual
        public string? ImageUrl { get; set; }       // رابط الصورة
        public string? FeaturesList { get; set; }   // الميزات (مفصولة بفاصلة)
        public string Status { get; set; } = "Available"; // حالة السيارة (افتراضياً متاحة)

        // --- الحقول القديمة ---
        public string? Color { get; set; }
        public string? RegistrationNumber { get; set; }
        public decimal PricePerDay { get; set; }

        // --- العلاقات (الجداول المرجعية) ---
        public int BrandId { get; set; }
        public Brand? Brand { get; set; }

        public int ModelId { get; set; }
        public Model? Model { get; set; }

        public int YearId { get; set; }
        public Year? Year { get; set; }

        public int FuelTypeId { get; set; }
        public FuelType? FuelType { get; set; }
    }
}