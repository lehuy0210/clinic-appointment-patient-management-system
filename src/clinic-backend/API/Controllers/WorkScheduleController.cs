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
        public IActionResult RegisterSpecialty([FromBody] DTO_RegisterSpecialtyRequest request)
        {
            var userIdClaim = User.FindFirst("id")?.Value ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            int currentUserId = Convert.ToInt32(userIdClaim);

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
        public async Task<IActionResult> RegisterSchedule([FromBody] DTO_WorkScheduleRequest request)
        {
            var userIdClaim = User.FindFirst("id")?.Value ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            int currentUserId = Convert.ToInt32(userIdClaim);

            int? targetUserId = null;
            string? targetDoctorId = null;

            if (User.IsInRole("VT-02"))
            {
                targetUserId = currentUserId;
            }
            else
            {
                targetDoctorId = request.DoctorId;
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
