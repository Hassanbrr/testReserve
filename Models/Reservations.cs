namespace test.Models
{
    // using System.ComponentModel.DataAnnotations; // اگر می‌خواهی MaxLength استفاده کنی

    public class Reservation
    {
        public int Id { get; set; }
        public int? UserId { get; set; }
        public User User { get; set; }

        public int? FieldId { get; set; }
        public Field Field { get; set; }

        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }

        public bool IsBooked { get; set; } = false;
        public bool IsContract { get; set; } = false;
        public DateTime? ContractEndDate { get; set; }

        // RepeatDays ...
        public string? RepeatDays { get; set; }

        public decimal Price { get; set; }
        public string PaymentStatus { get; set; } = "Pending";

        // ← اضافه کن این خط را:
        public string? CustomerName { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }


}
