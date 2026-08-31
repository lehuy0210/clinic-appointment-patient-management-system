using Dtos;
using Dtos.Dashboard;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Dashboard;

namespace API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/v1/dashboard")]
    public class DashboardController : ControllerBase
    {
        private readonly GetDashboardService _getDashboardService;

        public DashboardController(GetDashboardService getDashboardService)
        {
            _getDashboardService = getDashboardService;
        }


        [Authorize(Roles = "VT-01")]
        [HttpGet]
        // FR-11: Xem bảng điều khiển và báo cáo.
        // UC: TestCaseManagementAccount
        public async Task<IActionResult> GetMetrics([FromQuery] string? startDate, [FromQuery] string? endDate, [FromQuery] string? doctorId, [FromQuery] string? specialtyId)
        {
            DateOnly start = string.IsNullOrEmpty(startDate) ? new DateOnly(DateTime.Now.Year, DateTime.Now.Month, 1) : DateOnly.Parse(startDate);

            DateOnly end = string.IsNullOrEmpty(endDate) ? DateOnly.FromDateTime(DateTime.Now) : DateOnly.Parse(endDate);

            var filter = new DTO_DashboardFilter
            {
                StartDate = start,
                EndDate = end,
                DoctorId = doctorId,
                SpecialtyId = specialtyId
            };

            var data = await _getDashboardService.GetDashboardMetrics(filter);

            var successResponse = new SuccessResponse
            {
                Success = new SuccessDetailInfo
                {
                    Code = "GET_DASHBOARD_METRICS_SUCCESS",
                    Message = "Lấy dữ liệu báo cáo thống kê thành công"
                },
                DataReponse = data
            };

            return StatusCode(200, successResponse);
        }
    }
}
