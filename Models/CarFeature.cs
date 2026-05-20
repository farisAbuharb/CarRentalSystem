using System;

namespace CarRentalApp.Models
{
    public class CarFeature
    {
        public Guid CarId { get; set; }
        public Car Car { get; set; } = null!;

        public int FeatureId { get; set; }
        public Feature Feature { get; set; } = null!;
    }
}