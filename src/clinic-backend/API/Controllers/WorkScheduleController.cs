using Dtos;
using Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Repositories;
using Services;
using System.Security.Claims;
using System.Text.Json;

namespace API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/v1/schedules")]
    public class WorkScheduleController : ControllerBase
    {
        private readonly WorkScheduleService _workScheduleService;
        public WorkScheduleController(WorkScheduleService workScheduleService)
        {
            _workScheduleService = workScheduleService;
        }
        [Authorize(Roles = "VT-02")]
        [HttpPut("register-specialty")]
        // FR-05: Khai báo chuyên khoa.
        // UC: TestCaseWorkSchedule
        public IActionResult RegisterSpecialty([FromBody] DTO_RegisterSpecialtyRequest request)
        {
            var userIdClaim = User.FindFirst("id")?.Value ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdClaim, out int currentUserId))
            {
                throw new ArgumentException("UNAUTHORIZED: Session không hợp lệ hoặc đã hết hạn.");
            }

            _workScheduleService.RegisterSpecialty(currentUserId, request.SpecialtyId);

            var successResponse = new SuccessResponse
            {
                Success = new SuccessDetailInfo
                {
                    Code = "REGISTER_SPECIALTY_SUCCESS",
                    Message = "Đăng ký chuyên khoa thành công",
                    Details = new List<SuccessDetail>
                    {
                        new SuccessDetail { Field = "Id", Issue = currentUserId.ToString() },
                        new SuccessDetail { Field = "SpecialtyId", Issue = request.SpecialtyId }
                    }
                }
            };

            return StatusCode(201, successResponse);
        }
        [Authorize(Roles = "VT-01, VT-02")]
        [HttpPost]
        // FR-06: Quản lý lịch làm việc.
        // UC: TestCaseWorkSchedule
        public async Task<IActionResult> RegisterSchedule([FromBody] DTO_WorkScheduleRequest request)
        {
            var userIdClaim = User.FindFirst("id")?.Value ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdClaim, out int currentUserId))
            {
                throw new ArgumentException("UNAUTHORIZED: Session không hợp lệ hoặc đã hết hạn.");
            }

            int? targetUserId = null;
            string? targetDoctorId = null;

            if (User.IsInRole("VT-02"))
            {
                targetUserId = currentUserId;
                targetDoctorId = null;
            }
            else
            {
                targetDoctorId = request.DoctorId;
            }

            if (!ModelState.IsValid)
            {
                var errorMessage = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .FirstOrDefault()?.ErrorMessage ?? "Dữ liệu không hợp lệ.";

                var errorResponse = new
                {
                    error = new
                    {
                        code = "VALIDATION_ERROR",
                        message = errorMessage
                    }
                };

                return BadRequest(errorResponse);
            }

            bool isRegisteringDayOff = !string.IsNullOrEmpty(request.DayOff);

            if (isRegisteringDayOff)
            {
                if (string.IsNullOrEmpty(request.DayOff))
                {
                    return BadRequest(new { error = new { code = "VALIDATION_ERROR", message = "Danh sách ngày nghỉ không được để trống." } });
                }
            }
            else
            {
                if (request.Date == null || request.StartTime == null || request.EndTime == null || request.MaxSlots == null)
                {
                    return BadRequest(new { error = new { code = "VALIDATION_ERROR", message = "Vui lòng chọn đầy đủ Ngày làm việc, Khung giờ và Số lượng khám tối đa." } });
                }
            }

            await _workScheduleService.RegisterSchedule(targetUserId, request);

            var successResponse = new SuccessResponse
            {
                Success = new SuccessDetailInfo
                {
                    Code = "REGISTER_SCHEDULE_SUCCESS",
                    Message = "Đăng ký lịch làm việc thành công",
                    Details = new List<SuccessDetail>
                    {
                        new SuccessDetail { Field = "Id", Issue = targetDoctorId ?? targetUserId.ToString() }
                    }
                }
            };

            return StatusCode(201, successResponse);
        }
    }
}
