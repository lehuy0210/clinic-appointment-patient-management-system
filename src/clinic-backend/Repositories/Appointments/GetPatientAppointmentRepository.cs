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

        // FR-11: Xem lịch khám.
        // UC: TestCaseGetPatientAppointment
        public async Task<DTO_GetPatientAppointmentResponse?> GetPatientAppointment(string appointmentId, int userId)
        {
            string nameProc = "sp_GetPatientAppointment";
            DTO_GetPatientAppointmentResponse? appointment = null;

            using (var conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand(nameProc, conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@AppointmentId", SqlDbType.NVarChar).Value = appointmentId;
                cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;

                await conn.OpenAsync();

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        appointment = new DTO_GetPatientAppointmentResponse
                        {
                            AppointmentId = reader["AppointmentId"]?.ToString() ?? "",
                            DoctorName = reader["DoctorName"]?.ToString() ?? "",
                            AppointmentDate = Convert.ToDateTime(reader["AppointmentDate"]),
                            StartTime = TimeOnly.FromTimeSpan((TimeSpan)reader["StartTime"]),
                            EndTime = TimeOnly.FromTimeSpan((TimeSpan)reader["EndTime"]),
                            StatusName = reader["StatusName"]?.ToString() ?? ""
                        };
                    }
                }
            }
            return appointment;
        }

        // FR-11: Xem danh sách lịch khám của bệnh nhân.
        // UC: TestCaseGetPatientAppointment
        public async Task<List<DTO_PatientAppointmentListItemResponse>> GetAllPatientAppointments(int userId)
        {
            string nameProc = "sp_GetAllPatientAppointments";
            var appointments = new List<DTO_PatientAppointmentListItemResponse>();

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
                        appointments.Add(new DTO_PatientAppointmentListItemResponse
                        {
                            AppointmentId = reader["AppointmentId"]?.ToString() ?? "",
                            DoctorName = reader["DoctorName"]?.ToString() ?? "",

                            AppointmentDate = reader["AppointmentDate"] != DBNull.Value
                                ? Convert.ToDateTime(reader["AppointmentDate"])
                                : DateTime.MinValue,

                            StartTime = reader["StartTime"] != DBNull.Value
                                ? TimeOnly.FromTimeSpan((TimeSpan)reader["StartTime"])
                                : default,

                            EndTime = reader["EndTime"] != DBNull.Value
                                ? TimeOnly.FromTimeSpan((TimeSpan)reader["EndTime"])
                                : default,

                            StatusName = reader["StatusName"]?.ToString() ?? "Chờ xác nhận"
                        });
                    }
                }
            }
            return appointments;
        }
        // FR-11: Xem toàn bộ lịch khám.
        // UC: TestCaseGetPatientAppointment
        public async Task<List<DTO_PatientAppointmentManagementListItemResponse>> GetAllAppointments()
        {
            string nameProc = "sp_GetAllAppointments";
            var appointments = new List<DTO_PatientAppointmentManagementListItemResponse>();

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
                            appointments.Add(new DTO_PatientAppointmentManagementListItemResponse
                            {
                                AppointmentId = reader["AppointmentId"]?.ToString() ?? "",
                                FullName = reader["FullName"]?.ToString() ?? "",
                                Email = reader["Email"]?.ToString() ?? "",
                                PhoneNumber = reader["PhoneNumber"]?.ToString() ?? "",
                                DoctorName = reader["DoctorName"]?.ToString() ?? "",

                                AppointmentDate = reader["AppointmentDate"] != DBNull.Value
                                    ? Convert.ToDateTime(reader["AppointmentDate"])
                                    : DateTime.MinValue,

                                StartTime = reader["StartTime"] != DBNull.Value
                                    ? TimeOnly.FromTimeSpan((TimeSpan)reader["StartTime"])
                                    : default,

                                EndTime = reader["EndTime"] != DBNull.Value
                                    ? TimeOnly.FromTimeSpan((TimeSpan)reader["EndTime"])
                                    : default,

                                StatusName = reader["StatusName"]?.ToString() ?? ""
                            });
                        }
                    }
                }
            }
            return appointments;
        }
    }

}
