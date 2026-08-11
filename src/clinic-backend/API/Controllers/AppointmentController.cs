using Dtos;
using Dtos.Appointments;
using Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Appointments;
using System.Security.Claims;

namespace Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/v1/[controller]")]
    public class AppointmentController : ControllerBase
    {
        private readonly BookingAppointmentService _bookingAppointmentService;
        private readonly CancelAppointmentService _serviceCancelAppointment;
        private readonly UpdateAppointmentService _serviceUpdateAppointment;
        public AppointmentController(BookingAppointmentService bookingAppointmentService, CancelAppointmentService cancelAppointmentService, UpdateAppointmentService serviceUpdateAppointment)
        {
            _bookingAppointmentService = bookingAppointmentService;
            _serviceCancelAppointment = cancelAppointmentService;
            _serviceUpdateAppointment = serviceUpdateAppointment;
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

        [Authorize(Roles = "VT-03")]
        [HttpPut("cancel")]
        public async Task<IActionResult> CancelAppointment([FromBody] DTO_CancelAppointmentRequest request)
        {
            var userIdClaim = User.FindFirst("id")?.Value ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            int currentUserId = Convert.ToInt32(userIdClaim);

            await _serviceCancelAppointment.CancelAppointment(request, currentUserId);

            var successResponse = new SuccessResponse
            {
                Success = new SuccessDetailInfo
                {
                    Code = "CANCEL_APPOINTMENT_SUCCESS", 
                    Message = "Hủy lịch khám thành công.", 
                    Details = new List<SuccessDetail>
                    {
                         new SuccessDetail { Field = "appointmentId", Issue = request.AppointmentId }
                    }       
                }
            };

            return StatusCode(200, successResponse);
        }

        [Authorize(Roles = "VT-03")]
        [HttpPut("update")]
        public async Task<IActionResult> UpdateBooking([FromBody] DTO_UpdateAppointmentRequest request)
        {
            var userIdClaim = User.FindFirst("id")?.Value ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            int currentUserId = 0;

            if (!string.IsNullOrEmpty(userIdClaim) && int.TryParse(userIdClaim, out int parsedId))
            {
                currentUserId = parsedId;
            }

            var newAppointmentId = await _serviceUpdateAppointment.UpdateAppointment(request, currentUserId);

            var successResponse = new SuccessResponse
            {
                Success = new SuccessDetailInfo
                {
                    Code = "UPDATE_APPOINTMENT_SUCCESS",
                    Message = "Cập nhật lịch khám thành công.",
                    Details = new List<SuccessDetail>
                {
                    new SuccessDetail { Field = "oldAppointmentId", Issue = request.OldAppointmentId },
                    new SuccessDetail { Field = "newAppointmentId", Issue = newAppointmentId }
                }
                }
            };

            return StatusCode(200, successResponse);
        }
    }
}
