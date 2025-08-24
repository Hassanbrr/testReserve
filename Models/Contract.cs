namespace test.Models
{
    public class Contract
    {
        public int Id { get; set; }
        public int? UserId { get; set; }
        public User User { get; set; }


        public int? FieldId { get; set; }
        public Field Field { get; set; }


        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        // DaysOfWeek: comma-separated DayOfWeek ints
        public string DaysOfWeek { get; set; }
        public TimeSpan TimeFrom { get; set; }
        public TimeSpan TimeTo { get; set; }


        public decimal TotalPrice { get; set; }
        public string Status { get; set; } = "Active"; // Active, Cancelled


        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
