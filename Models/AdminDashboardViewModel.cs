using System.Collections.Generic;

namespace CarRentalApp.Models
{
    public class AdminDashboardViewModel
    {
        public IEnumerable<Car> Cars { get; set; } = null!;
        public IEnumerable<Booking> Bookings { get; set; } = null!;
        public string ActiveTab { get; set; } = "cars";
    }
}