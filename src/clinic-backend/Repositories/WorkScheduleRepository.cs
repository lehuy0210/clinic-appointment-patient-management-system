using Entities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories
{
    public class WorkScheduleRepository
    {
        private readonly string connectionString;
        public WorkScheduleRepository()
        {
            connectionString = string.Empty;
        }

        public WorkScheduleRepository(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection")
                                ?? throw new InvalidOperationException("Connection string không tìm thấy");
        }
        // FR-05: Khai báo chuyên khoa.
        // UC: TestCaseWorkSchedule
        public virtual void RegisterSpecialty(int userId, string specialtyId)
        {
            string nameProc = "sp_registerSpecialty";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(nameProc, conn);
                cmd.CommandType = CommandType.StoredProcedure;


                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@specialtyId", specialtyId);

                conn.Open();
                cmd.ExecuteNonQuery();
            }


        }

        // FR-06: Quản lý lịch làm việc.
        // UC: TestCaseWorkSchedule
        public virtual async Task RegisterSchedule(int? Id, string? doctorId, DateOnly date, string? dayOff, TimeOnly startTime, TimeOnly endTime, int maxSlots)
        {
            string nameProc = "sp_registerSchedule";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(nameProc, conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@UserId", Id);
                cmd.Parameters.AddWithValue("@DoctorId", string.IsNullOrEmpty(doctorId) ? DBNull.Value : (object)doctorId);
                cmd.Parameters.AddWithValue("@Date", date);
                if (string.IsNullOrEmpty(dayOff))
                {
                    cmd.Parameters.AddWithValue("@DayOff", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@DayOff", dayOff);
                }
                cmd.Parameters.AddWithValue("@StartTime", startTime);
                cmd.Parameters.AddWithValue("@EndTime", endTime);
                cmd.Parameters.AddWithValue("@MaxSlots", maxSlots);

                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
        }
    }
}
