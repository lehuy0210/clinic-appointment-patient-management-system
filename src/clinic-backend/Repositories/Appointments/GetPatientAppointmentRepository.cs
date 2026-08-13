using Dtos.Appointments;
using Entities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Appointments
{
    public class GetPatientAppointmentRepository
    {
        private readonly string _connectionString;

        public GetPatientAppointmentRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                                ?? throw new InvalidOperationException("Connection string không tìm thấy");
        }

        public async Task<List<DTO_GetPatientAppointmentResponse>> GetPatientAppointment(int userId)
        {
            string nameProc = "sp_GetPatientAppointment";
            var appointment = new List<DTO_GetPatientAppointmentResponse>();

            using (var conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand(nameProc, conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;

                await conn.OpenAsync();

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        appointment.Add(new DTO_GetPatientAppointmentResponse
                        {
                            AppointmentId = reader["AppointmentId"]?.ToString() ?? "",
                            DoctorId = reader["DoctorId"]?.ToString() ?? "",
                            AppointmentDate = Convert.ToDateTime(reader["AppointmentDate"]),
                            StartTime = (TimeOnly)reader["StartTime"],
                            EndTime = (TimeOnly)reader["EndTime"],
                            StatusId = reader["StatusId"]?.ToString() ?? "",
                            StatusName = reader["StatusName"]?.ToString() ?? ""
                        });
                    }
                }
            }
            return appointment;
        }
    }

}
