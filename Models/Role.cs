using System.Collections.Generic;

namespace CarRentalApp.Models
{
    public class Role
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty; // Admin, Client

        public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    }
}