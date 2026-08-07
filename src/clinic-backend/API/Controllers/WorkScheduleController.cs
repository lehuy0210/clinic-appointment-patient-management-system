using Dtos;
using Entities;
using Microsoft.AspNetCore.Mvc;
using Repositories;
using Services;
using System.Text.Json;

namespace API.Controllers
{
    [ApiController]
    [Route("api/v1/schedules")]
    public class WorkScheduleController : ControllerBase
    {
        private readonly WorkScheduleService _workScheduleService;
        public WorkScheduleController(WorkScheduleService workScheduleService)
        {
            _workScheduleService = workScheduleService;
        }
        [HttpPut("register-specialty/{Id}")]
        public IActionResult RegisterSpecialty([FromRoute] int Id, [FromBody] DTO_RegisterSpecialtyRequest request)
        {
            _workScheduleService.RegisterSpecialty(Id, request.SpecialtyId);

            var successResponse = new SuccessResponse
            {
                Success = new SuccessDetailInfo
                {
                    Code = "REGISTER_SPECIALTY_SUCCESS",
                    Message = "Đăng ký chuyên khoa thành công",
                    Details = new List<SuccessDetail>
                    {
                        new SuccessDetail { Field = "Id", Issue = Id.ToString() },
                        new SuccessDetail { Field = "SpecialtyId", Issue = request.SpecialtyId }
                    }
                }
            };

            return StatusCode(201, successResponse);
        }

        [HttpPost]
        public async Task<IActionResult> RegisterSchedule([FromBody] DTO_WorkScheduleRequest request)
        {
            await _workScheduleService.RegisterSchedule(request);

            var successResponse = new SuccessResponse
            {
                Success = new SuccessDetailInfo
                {
                    Code = "REGISTER_SCHEDULE_SUCCESS",
                    Message = "Đăng ký lịch làm việc thành công",
                    Details = new List<SuccessDetail>
                    {
                        new SuccessDetail { Field = "DoctorId", Issue = request.DoctorId }
                    }
                }
            };

            return StatusCode(201, successResponse);
        }
    }
}
