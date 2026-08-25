using Dtos.Appointments;
using Entities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Repositories.Appointments
{
    public class CancelAppointmentRepository
    {
        private readonly string _connectionString;

        public CancelAppointmentRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                                ?? throw new InvalidOperationException("Connection string không tìm thấy");
        }

        // FR-12: Hủy lịch khám.
        // UC: TestCaseCancelAppointment
        public virtual async Task<DTO_AppointmentInfo?> GetAppointmentInfo(string appointmentId)
        {
            DTO_AppointmentInfo? info = null;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync();

                string query = @"
                    SELECT AppointmentId, PatientId, StatusId, TimeSlotId 
                    FROM view_AppointmentInfo 
                    WHERE AppointmentId = @AppointmentId";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.CommandType = System.Data.CommandType.Text;

                cmd.Parameters.AddWithValue("@AppointmentId", appointmentId);

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        info = new DTO_AppointmentInfo
                        {
                            AppointmentId = reader["AppointmentId"].ToString() ?? string.Empty,
                            PatientId = reader["PatientId"].ToString() ?? string.Empty,
                            StatusId = reader["StatusId"].ToString() ?? string.Empty,
                            TimeSlotId = reader["TimeSlotId"].ToString() ?? string.Empty
                        };
                    }
                }
            }

            return info;
        }

        // FR-12: Hủy lịch khám.
        // UC: TestCaseCancelAppointment
        public virtual async Task CancelAppointment(string appointmentId, string timeSlotId, int currentUserId)
        {
            string nameProc = "sp_CancelAppointment";

            using (var conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand(nameProc, conn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@AppointmentId", appointmentId);
                cmd.Parameters.AddWithValue("@TimeSlotId", timeSlotId ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Id", currentUserId);
                cmd.Parameters.AddWithValue("@Content", $"Lễ tân (ID: {currentUserId}) hủy lịch hẹn {appointmentId}");

                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
        }
    }
}
