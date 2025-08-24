using System.Diagnostics.Contracts;

namespace test.Models
{
    public class Field
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }
        public decimal PricePerSlot { get; set; }


        // Navigation
        public ICollection<Reservation>? Reservations { get; set; }
        public ICollection<Contract>? Contracts { get; set; }
    }
}
