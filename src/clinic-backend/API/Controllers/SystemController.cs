using Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.SystemLog;

namespace API.Controllers
{
    [Authorize]
    [Route("api/v1/logs")]
    [ApiController]
    public class SystemController : ControllerBase
    {
        private readonly GetSystemLogService _getSystemLogService;
        public SystemController(GetSystemLogService getSystemLogService)
        {
            _getSystemLogService = getSystemLogService;
        }

        [Authorize(Roles = "VT-01")]
        [HttpGet]
        // FR-04: Xem nhật ký hệ thống.
        // UC: TestCaseManagementAccount
        public async Task<IActionResult> GetSystemLogs()
        {
            var logs = await _getSystemLogService.GetSystemLogs();

            var successResponse = new SuccessResponse
            {
                Success = new SuccessDetailInfo
                {
                    Code = "GET_SYSTEM_LOGS_SUCCESS",
                    Message = "Lấy lịch sử hệ thống thành công",
                    Details = new List<SuccessDetail>()
                },
                DataReponse = logs
            };

            return StatusCode(200, successResponse);
        }
    }
}
