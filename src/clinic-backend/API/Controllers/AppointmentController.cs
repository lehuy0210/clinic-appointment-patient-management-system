using Dtos;
using Dtos.Appointments;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Appointments;
using System.Security.Claims;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class AppointmentController : ControllerBase
    {
        private readonly BookingAppointmentService _bookingAppointmentService;
        public AppointmentController(BookingAppointmentService bookingAppointmentService)
        {
            _bookingAppointmentService = bookingAppointmentService;
        }
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> CreateBooking([FromBody] DTO_AppointmentRequest request)
        {
            var userIdClaim = User.FindFirst("id")?.Value ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            int? currentUserId = null;

            if (!string.IsNullOrEmpty(userIdClaim) && int.TryParse(userIdClaim, out int parsedId))
            {
                currentUserId = parsedId;
            }

            var appointmentId = await _bookingAppointmentService.EnqueueOrExecuteBooking(currentUserId, request);

            var successResponse = new SuccessResponse
            {
                Success = new SuccessDetailInfo
                {
                    Code = "BOOKING_APPOINTMENT_SUCCESS",
                    Message = "Đặt lịch khám thành công.",
                    Details = new List<SuccessDetail>
                    {
                        new SuccessDetail { Field = "appointmentId", Issue = appointmentId }
                    }
                }
            };

             return StatusCode(200, successResponse);

        }

    }
}
