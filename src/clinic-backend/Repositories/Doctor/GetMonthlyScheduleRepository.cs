using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Doctor
{
    public class GetMonthlyScheduleRepository
    {
        private readonly string _connectionString;

        public GetMonthlyScheduleRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                                ?? throw new InvalidOperationException("Connection string không tìm thấy");
        }

        // FR-06: Xem lịch làm việc của bác sĩ.
        // UC: TestCaseWorkSchedule
        public async Task<(List<DateTime> WorkDates, string? DayOffString)> GetMonthlySchedule(int userId, int month, int year)
        {
            var workDates = new List<DateTime>();
            string? dayOffString = null;

            using (var conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync();

                using (var command = new SqlCommand("sp_GetDoctorMonthlySchedule", conn))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@UserId", userId);
                    command.Parameters.AddWithValue("@Month", month);
                    command.Parameters.AddWithValue("@Year", year);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            workDates.Add(reader.GetDateTime(0));
                        }

                        if (await reader.NextResultAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                dayOffString = reader.IsDBNull(0) ? null : reader.GetString(0);
                            }
                        }
                    }
                }
            }
            return (workDates, dayOffString);
        }
    }
}
