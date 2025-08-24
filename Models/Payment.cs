namespace test.Models
{
    public class Payment
    {
        public int Id { get; set; }
        public int? ReservationId { get; set; }
        public Reservation? Reservation { get; set; }


        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;
        public string? Status { get; set; } // Success, Failed, Pending
        public string? TransactionId { get; set; }
    }
}
