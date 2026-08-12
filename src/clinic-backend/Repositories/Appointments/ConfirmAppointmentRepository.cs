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
    public class ConfirmAppointmentRepository
    {
        private readonly string _connectionString;

        public ConfirmAppointmentRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                                ?? throw new InvalidOperationException("Connection string không tìm thấy");
        }

        public async Task ConfirmAppointment(string appointmentId, string newStatusId, int updatedBy, string? currentDoctorId)
        {
            string nameProc = "sp_ConfirmAppointment";

            using (var conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand(nameProc, conn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@AppointmentId", appointmentId);
                cmd.Parameters.AddWithValue("@NewStatusId", newStatusId);
                cmd.Parameters.AddWithValue("@UpdatedBy", updatedBy);

                cmd.Parameters.Add("@CurrentDoctorId", System.Data.SqlDbType.NVarChar, 10).Value = string.IsNullOrEmpty(currentDoctorId) ? DBNull.Value : currentDoctorId;

                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();


            }
        }
    }
}
