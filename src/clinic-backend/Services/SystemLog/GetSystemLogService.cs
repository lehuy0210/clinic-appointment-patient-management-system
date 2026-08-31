using Dtos.SystemLog;
using Repositories.SystemLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.SystemLog
{
    public class GetSystemLogService
    {
        private readonly GetSystemLogRepository _getSystemLogRepository;

        public GetSystemLogService(GetSystemLogRepository getSystemLogRepository)
        {
            _getSystemLogRepository = getSystemLogRepository;
        }

        // FR-04: Xem nhật ký hệ thống.
        // UC: TestCaseManagementAccount
        public async Task<List<DTO_SystemLogResponse>> GetSystemLogs()
        {
            return await _getSystemLogRepository.GetSystemLogs();
        }
    }
}
