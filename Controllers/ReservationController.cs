using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using test.Models;
using test.Models.Dto;
using test.Services;

namespace test.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReservationController : ControllerBase
    {
        private readonly ReservationService _service;
        public ReservationController(ReservationService service) { _service = service; }
        [HttpGet]
        public IActionResult Get([FromQuery] DateTime start, [FromQuery] DateTime end, [FromQuery] int? fieldId)
        {
            var reservations = _service.GetReservationsRange(start.ToUniversalTime(), end.ToUniversalTime(), fieldId);

            var events = reservations.Select(r => new {
                id = r.Id,
                title = r.IsBooked ? "رزرو شده" : "آزاد",
                // تبدیل به LocalTime و فرمت ISO 8601
                start = r.StartTime.ToLocalTime().ToString("s"),
                end = r.EndTime.ToLocalTime().ToString("s"),
                color = r.IsBooked ? "#d9534f" : "#5cb85c",
                extendedProps = new { r.IsContract, r.UserId, r.FieldId, r.CustomerName }
            });

            return Ok(events);
        }

        [HttpPost("book")]
        public IActionResult Book([FromBody] ReservationRequestDto dto)
        {
            if (ModelState.IsValid)
            {
             
                var (success, message, created) = _service.BookReservation(dto);
                if (!success) return BadRequest(new { message });
                return Ok(new { message, createdCount = created });
            }
            else
            {
                return NoContent();

            }

        }

        [HttpPost("cancel/{id}")]
        public IActionResult Cancel(int id)
        {
            var ok = _service.CancelReservation(id);
            if (!ok) return NotFound(new { message = "رزرو پیدا نشد." });
            return Ok(new { message = "رزرو لغو شد." });
        }

        [HttpPost("contract/cancel/{id}")]
        public IActionResult CancelContract(int id, [FromQuery] bool cancelOccurrences = true)
        {
            var ok = _service.CancelContract(id, cancelOccurrences);
            if (!ok) return NotFound(new { message = "قرارداد پیدا نشد." });
            return Ok(new { message = "قرارداد لغو شد." });
        }
    }


}
