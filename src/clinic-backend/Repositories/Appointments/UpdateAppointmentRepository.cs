using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Repositories.Appointments
{
    public class UpdateAppointmentRepository
    {
        private readonly string _connectionString;

        public UpdateAppointmentRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                                ?? throw new InvalidOperationException("Connection string không tìm thấy");
        }

        // FR-13: Cập nhật lịch khám.
        // UC: TestCaseUpdateAppointment
        public virtual async Task<string> UpdateAppointment(string oldAppointmentId, string patientId, string newTimeSlotId, int updatedByUserId)
        {
            string nameProc = "sp_UpdateAppointment";

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand(nameProc, conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@OldAppointmentId", oldAppointmentId);
                cmd.Parameters.AddWithValue("@PatientId", patientId);
                cmd.Parameters.AddWithValue("@NewTimeSlotId", newTimeSlotId);
                cmd.Parameters.AddWithValue("@UpdatedBy", updatedByUserId);
                var outputParam = new SqlParameter("@NewAppointmentId", SqlDbType.NVarChar, 10)
                {
                    Direction = ParameterDirection.Output
                };

                cmd.Parameters.Add(outputParam);

                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();

                return outputParam.Value.ToString() ?? string.Empty;

            }
        }


    }
}
