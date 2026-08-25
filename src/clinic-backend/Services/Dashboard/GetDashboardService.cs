using Dtos.Dashboard;
using Repositories.Dashboard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Dashboard
{
    public class GetDashboardService
    {
        private readonly GetDashboardRepository _getDashboardRepository;

        public GetDashboardService(GetDashboardRepository getDashboardRepository)
        {
            _getDashboardRepository = getDashboardRepository;
        }

        // FR-11: Xem bảng điều khiển và báo cáo.
        // UC: TestCaseManagementAccount
        public async Task<DTO_DashboardResponse> GetDashboardMetrics(DTO_DashboardFilter filter)
        {
            if (filter.StartDate > filter.EndDate)
            {
                throw new ArgumentException("Ngày bắt đầu không được lớn hơn ngày kết thúc.");
            }

            return await _getDashboardRepository.GetDashboardMetrics(filter);
        }
    }
}
