using test.Models;
using test.Models.Dto;
using test.Models.Enums;

namespace test.Services
{
    public class ReservationService
    {
        private readonly ApplicationDbContext _context;

        public ReservationService(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<Reservation> GetReservationsRange(DateTime start, DateTime end, int? fieldId = null)
        {
            var q = _context.Reservations.AsQueryable();

            // اصلاح شرط بازه: هم‌پوشانی رزروها رو هم بیاره
            q = q.Where(r => r.StartTime < end && r.EndTime > start);

            if (fieldId.HasValue)
                q = q.Where(r => r.FieldId == fieldId.Value);

            return q.ToList();
        }

        // Returns (success, message, createdCount)
        public (bool Success, string Message, int CreatedCount) BookReservation(ReservationRequestDto dto)
        {
            using var tx = _context.Database.BeginTransaction();
            try
            {
                if (dto.EndTime <= dto.StartTime)
                    return (false, "زمان پایان باید بعد از زمان شروع باشد.", 0);

                var duration = dto.EndTime - dto.StartTime;
                var repeatDays = (dto.RepeatDays != null && dto.RepeatDays.Any())
                                    ? dto.RepeatDays
                                    : new List<int> { (int)dto.StartTime.DayOfWeek };

                // تبدیل به UTC برای مقایسه
                var startUtc = dto.StartTime.ToUniversalTime();
                var endUtc = dto.EndTime.ToUniversalTime();

                if (!dto.IsContract)
                {
                    // single booking
                    bool conflict = _context.Reservations.Any(r => r.FieldId == dto.FieldId
                                                && r.IsBooked
                                                && (startUtc < r.EndTime && endUtc > r.StartTime));
                    if (conflict)
                        return (false, "زمان انتخاب‌شده با یک رزرو دیگر تداخل دارد.", 0);

                    var reservation = new Reservation
                    {
                        UserId = dto.UserId,
                        FieldId = dto.FieldId,
                        StartTime = startUtc,
                        EndTime = endUtc,
                        IsBooked = true,
                        IsContract = false,
                        Price = dto.PricePerSlot,
                        CustomerName = dto.CustomerName,
                        CreatedAt = DateTime.UtcNow
                    };

                  
                    _context.Reservations.Add(reservation);
                    _context.SaveChanges();
                    tx.Commit();
                    return (true, "رزرو با موفقیت انجام شد.", 1);
                }
                else
                {
                    // contractual booking: generate occurrences
                    var contractStart = dto.StartTime.Date;
                    var contractEnd = contractStart.AddMonths(dto.ContractMonths).AddDays(-1);

                    // create contract entity
                    var contract = new Contract
                    {
                        UserId = dto.UserId,
                        FieldId = dto.FieldId,
                        StartDate = contractStart,
                        EndDate = contractEnd,
                        DaysOfWeek = string.Join(',', repeatDays),
                        TimeFrom = dto.StartTime.TimeOfDay,
                        TimeTo = dto.EndTime.TimeOfDay,
                        TotalPrice = 0m,
                        Status = "Active",
                        CreatedAt = DateTime.UtcNow
                    };
                    _context.Contracts.Add(contract);
                    _context.SaveChanges(); // save to get contract.Id

                    var occurrences = new List<Reservation>();
                    var current = contractStart;
                    while (current <= contractEnd)
                    {
                        if (repeatDays.Contains((int)current.DayOfWeek))
                        {
                            var start = (current.Date + dto.StartTime.TimeOfDay).ToUniversalTime();
                            var end = (start + duration);

                            bool conflict = _context.Reservations.Any(r => r.FieldId == dto.FieldId
                                                            && r.IsBooked
                                                            && (start < r.EndTime && end > r.StartTime));

                            if (conflict)
                            {
                                if (dto.ConflictMode == ConflictResolutionMode.AbortOnAnyConflict)
                                {
                                    tx.Rollback();
                                    return (false, $"تداخل در تاریخ {current:yyyy-MM-dd} وجود دارد. عملیات لغو شد.", 0);
                                }
                                else
                                {
                                    // Skip this occurrence (do nothing)
                                }
                            }
                            else
                            {
                                occurrences.Add(new Reservation
                                {
                                    UserId = dto.UserId,
                                    FieldId = dto.FieldId,
                                    StartTime = start,
                                    EndTime = end,
                                    IsBooked = true,
                                    IsContract = true,
                                    ContractEndDate = contractEnd,
                                    RepeatDays = contract.DaysOfWeek,
                                    Price = dto.PricePerSlot,
                                    CustomerName = dto.CustomerName,
                                    CreatedAt = DateTime.UtcNow
                                });
                            }
                        }
                        current = current.AddDays(1);
                    }

                    if (!occurrences.Any())
                    {
                        tx.Rollback();
                        return (false, "در بازه قراردادی هیچ تاریخ بدون تداخل وجود نداشت.", 0);
                    }

                    _context.Reservations.AddRange(occurrences);
                    contract.TotalPrice = occurrences.Sum(o => o.Price);
                    _context.SaveChanges();
                    tx.Commit();
                    return (true, $"قرارداد ثبت شد و {occurrences.Count} نوبت ایجاد شد.", occurrences.Count);
                }
            }
            catch (Exception ex)
            {
                tx.Rollback();
                // log exception
                return (false, "خطای سرور: " + ex.Message, 0);
            }
        }

        public bool CancelReservation(int reservationId)
        {
            var r = _context.Reservations.Find(reservationId);
            if (r == null) return false;
            r.IsBooked = false;
            r.PaymentStatus = "Canceled";
            _context.SaveChanges();
            return true;
        }

        public bool CancelContract(int contractId, bool cancelOccurrences = true)
        {
            var c = _context.Contracts.Find(contractId);
            if (c == null) return false;
            c.Status = "Cancelled";
            if (cancelOccurrences)
            {
                var occurrences = _context.Reservations
                    .Where(r => r.IsContract
                             && r.ContractEndDate == c.EndDate
                             && r.FieldId == c.FieldId
                             && r.UserId == c.UserId);

                foreach (var occ in occurrences)
                {
                    occ.IsBooked = false;
                    occ.PaymentStatus = "Canceled";
                }
            }
            _context.SaveChanges();
            return true;
        }
    }
}
