using Dtos.AvailableSlot;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.AvailableSlot
{
    //AI sinh ra
    public class AvailableSlotRepository
    {
        private readonly string _connectionString;

        public AvailableSlotRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                                ?? throw new InvalidOperationException("Connection string không tìm thấy");
        }

        // FR-10: Xem khung giờ còn trống để đặt lịch.
        // UC: TestCaseBookingAppointment
        public virtual async Task<DTO_DoctorScheduleResponse> GetAvailableSchedule(string doctorId, int userId, string roleId)
        {
            var response = new DTO_DoctorScheduleResponse();
            var slots = new List<DTO_AvailableSlotResponse>();
            string doctorDayOffStr = string.Empty;

            string procName = "sp_GetAvailableSlotsByDoctor";

            using (var conn = new SqlConnection(_connectionString))
            {
                using (var cmd = new SqlCommand(procName, conn))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@DoctorId", doctorId);
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    cmd.Parameters.AddWithValue("@RoleId", roleId);

                    await conn.OpenAsync();

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {

                            if (string.IsNullOrEmpty(doctorDayOffStr) && reader["DayOff"] != DBNull.Value)
                            {
                                doctorDayOffStr = reader["DayOff"].ToString() ?? "";
                            }

                            slots.Add(new DTO_AvailableSlotResponse
                            {
                                TimeSlotId = reader["TimeSlotId"].ToString() ?? string.Empty,
                                Date = reader["Date"] != DBNull.Value ? Convert.ToDateTime(reader["Date"]).ToString("yyyy-MM-dd") : string.Empty,
                                StartTime = reader["StartTime"] != DBNull.Value ? ((TimeSpan)reader["StartTime"]).ToString(@"hh\:mm") : string.Empty,
                                EndTime = reader["EndTime"] != DBNull.Value ? ((TimeSpan)reader["EndTime"]).ToString(@"hh\:mm") : string.Empty,
                                RemainingSlots = reader["RemainingSlots"] != DBNull.Value ? Convert.ToInt32(reader["RemainingSlots"]) : 0
                            });
                        }
                    }
                }
            }

            if (!string.IsNullOrWhiteSpace(doctorDayOffStr))
            {
                var offDaysList = doctorDayOffStr
                    .Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(d => d.Trim())
                    .ToList();

                slots = slots.Where(s => !offDaysList.Any(off => s.Date.Contains(off))).ToList();
            }

            response.Slots = slots;
            response.AvailableDates = slots.Select(s => s.Date).Distinct().ToList();

            return response;
        }
    }
}
