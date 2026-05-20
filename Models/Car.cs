using System;
using System.Collections.Generic;
using CarRentalApp.Models.Enums;

namespace CarRentalApp.Models
{
    public class Car
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        
        public int BrandId { get; set; }
        public Brand Brand { get; set; } = null!;

        public int ModelId { get; set; }
        public Model Model { get; set; } = null!;

        public int YearId { get; set; }
        public Year Year { get; set; } = null!;

        public int FuelTypeId { get; set; }
        public FuelType FuelType { get; set; } = null!;

        public int SeatsCount { get; set; }
        public string Transmission { get; set; } = string.Empty;
        public decimal PricePerDay { get; set; }
        
        public CarStatus Status { get; set; } = CarStatus.Available;
        public CarTypeEnum CarType { get; set; }
        public string ImageUrl { get; set; } = string.Empty;

        public ICollection<CarFeature> CarFeatures { get; set; } = new List<CarFeature>();
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}