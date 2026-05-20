using System;
using CarRentalApp.Models.Enums;

namespace CarRentalApp.Models
{
    public class Booking
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid CarId { get; set; }
        public Car Car { get; set; } = null!;

        public Guid ClientId { get; set; }
        public User Client { get; set; } = null!;

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal TotalPrice { get; set; }
        
        public BookingStatus Status { get; set; } = BookingStatus.Pending;

        // علاقة 1-to-1 مع الدفع
        public Payment? Payment { get; set; } 
    }
}