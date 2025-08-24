using test.Models.Enums;

namespace test.Models.Dto
{
    public class ReservationRequestDto
    {
        public int? UserId { get; set; }
        public int? FieldId { get; set; }
        public DateTime StartTime { get; set; }   // ISO datetime (فرانت toISOString ارسال می‌کند -> UTC)
        public DateTime EndTime { get; set; }
        public string CustomerName { get; set; }
        public bool IsContract { get; set; } = false;
        public List<int>? RepeatDays { get; set; } = new List<int>(); // 0=Sun .. 6=Sat (JS)
        public int ContractMonths { get; set; } = 3;
        public decimal PricePerSlot { get; set; } = 0m;
        public ConflictResolutionMode? ConflictMode { get; set; } = ConflictResolutionMode.AbortOnAnyConflict;
    }

}
