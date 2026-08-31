using Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Doctor;

namespace API.Controllers
{
    [Authorize]
    [Route("api/doctors")]
    [ApiController]
    public class DoctorController : ControllerBase
    {
        private readonly GetDoctorService _getDoctorService;
        private readonly GetSpecialtyService _getSpecialtyService;
        private readonly GetMonthlyScheduleService _getMonthlyScheduleService;

        public DoctorController(GetDoctorService getDoctorService, GetSpecialtyService getSpecialtyService, GetMonthlyScheduleService getMonthlyScheduleService)
        {
            _getDoctorService = getDoctorService;
            _getSpecialtyService = getSpecialtyService;
            _getMonthlyScheduleService = getMonthlyScheduleService;
        }

        [HttpGet]
        [AllowAnonymous]
        // FR-05: Xem bác sĩ theo chuyên khoa.
        // UC: TestCaseWorkSchedule
        public async Task<IActionResult> GetDoctorsBySpecialtyId([FromQuery] string specialtyId)
        {
            var doctors = await _getDoctorService.GetDoctorsBySpecialtyId(specialtyId);

            var successResponse = new SuccessResponse
            {
                Success = new SuccessDetailInfo
                {
                    Code = "GET_DOCTORS_SUCCESS",
                    Message = "Lấy danh sách bác sĩ thành công",
                    Details = new List<SuccessDetail>
                        {
                            new SuccessDetail { Field = "SpecialtyId", Issue = specialtyId }
                        }
                },
                DataReponse = doctors
            };

            return StatusCode(200, successResponse);
        }

        [HttpGet("specialties")]
        [AllowAnonymous]
        // FR-05: Xem danh sách chuyên khoa.
        // UC: TestCaseWorkSchedule
        public async Task<IActionResult> GetSpecialtyList()
        {
            var specialties = await _getSpecialtyService.GetSpecialtyList();

            var successResponse = new SuccessResponse
            {
                Success = new SuccessDetailInfo
                {
                    Code = "GET_SPECIALTIES_SUCCESS",
                    Message = "Lấy danh sách chuyên khoa thành công",
                    Details = new List<SuccessDetail>()
                },
                DataReponse = specialties
            };

            return StatusCode(200, successResponse);
        }

        [Authorize(Roles = "VT-01, VT-02")]
        [HttpGet("my-schedule")]
        // FR-06: Xem lịch làm việc của bác sĩ.
        // UC: TestCaseWorkSchedule
        public async Task<IActionResult> GetMySchedule([FromQuery] int month, [FromQuery] int year)
        {
            var userIdClaim = User.FindFirst("id")?.Value ?? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            int? currentUserId = null;

            if (!string.IsNullOrEmpty(userIdClaim) && int.TryParse(userIdClaim, out int parsedId))
            {
                currentUserId = parsedId;
            }

            if (currentUserId == null)
            {
                return Unauthorized(new { message = "Không xác định được danh tính bác sĩ. Vui lòng đăng nhập lại." });
            }

            string? doctorId = currentUserId.ToString();

            var scheduleData = await _getMonthlyScheduleService.GetMyMonthSchedule(currentUserId.Value, month, year);

            var successResponse = new SuccessResponse
            {
                Success = new SuccessDetailInfo
                {
                    Code = "GET_SCHEDULE_SUCCESS",
                    Message = "Lấy lịch làm việc và ngày nghỉ thành công",
                    Details = new List<SuccessDetail>
                    {
                        new SuccessDetail { Field = "MonthYear", Issue = $"{month}/{year}" }
                    }
                },
                DataReponse = scheduleData
            };

            return StatusCode(200, successResponse);
        }
    }
}
