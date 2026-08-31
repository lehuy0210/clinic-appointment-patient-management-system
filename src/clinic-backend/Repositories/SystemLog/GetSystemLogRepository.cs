using Dtos.SystemLog;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.SystemLog
{
    public class GetSystemLogRepository
    {
        private readonly string _connectionString;

        public GetSystemLogRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                                ?? throw new InvalidOperationException("Connection string không tìm thấy");
        }

        // FR-04: Xem nhật ký hệ thống.
        // UC: TestCaseManagementAccount
        public async Task<List<DTO_SystemLogResponse>> GetSystemLogs()
        {
            string nameProc = "sp_GetSystemLogs";
            var logs = new List<DTO_SystemLogResponse>();

            using (var conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(nameProc, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    await conn.OpenAsync();

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            logs.Add(new DTO_SystemLogResponse
                            {
                                LogId = reader["LogId"]?.ToString() ?? "",

                                UserName = reader["UserName"]?.ToString() ?? "Hệ thống",

                                Content = reader["Content"] != DBNull.Value
                                    ? reader["Content"].ToString() ?? ""
                                    : "",

                                Timestamp = reader["Timestamp"] != DBNull.Value
                                    ? Convert.ToDateTime(reader["Timestamp"])
                                    : (DateTime?)null
                            });
                        }
                    }
                }
            }
            return logs;
        }
    }
}
