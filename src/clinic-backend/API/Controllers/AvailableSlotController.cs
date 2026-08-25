using Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.AvailableSlot;
using System.Security.Claims;

namespace API.Controllers
{
    [Authorize]
    [Route("api/available-slots")]
    [ApiController]
    public class AvailableSlotController : ControllerBase
    {
        private readonly AvailableSlotService _availableSlotService;

        public AvailableSlotController(AvailableSlotService availableSlotService)
        {
            _availableSlotService = availableSlotService;
        }

        [HttpGet]
        [AllowAnonymous]
        // FR-10: Xem khung giờ còn trống để đặt lịch.
        // UC: TestCaseBookingAppointment
        public async Task<IActionResult> GetAvailableSlotsByDoctor([FromQuery] string doctorId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(doctorId))
                {
                    return BadRequest(new { message = "DoctorId không được để trống." });
                }

                int currentUserId = 0;
                string currentRoleId = "";

                if (User.Identity != null && User.Identity.IsAuthenticated)
                {
                    var userIdClaim = User.FindFirst("id")?.Value ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                    if (!string.IsNullOrEmpty(userIdClaim) && int.TryParse(userIdClaim, out int parsedId))
                    {
                        currentUserId = parsedId;
                    }

                    if (User.IsInRole("VT-04"))
                    {
                        currentRoleId = "VT-04";
                    }
                }

                var scheduleData = await _availableSlotService.GetAvailableSchedule(doctorId, currentUserId, currentRoleId);

                var successResponse = new SuccessResponse
                {
                    Success = new SuccessDetailInfo
                    {
                        Code = "GET_AVAILABLE_SLOTS_SUCCESS",
                        Message = "Lấy lịch khám thành công.",
                        Details = new List<SuccessDetail>
                        {
                            new SuccessDetail { Field = "DoctorId", Issue = doctorId }
                        }
                    },
                    DataReponse = scheduleData
                };

                return StatusCode(200, successResponse);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi máy chủ: " + ex.Message });
            }
        }

    }
}
