using System.Collections.Generic;

namespace CarRentalApp.Models
{
    public class Year
    {
        public int Id { get; set; }
        public int YearValue { get; set; }

        public ICollection<Car> Cars { get; set; } = new List<Car>();
    }
}