using Dtos.Doctor;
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
    public class GetDoctorRepository
    {
        private readonly string _connectionString;

        public GetDoctorRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                                ?? throw new InvalidOperationException("Connection string không tìm thấy");
        }

        // FR-05: Xem bác sĩ theo chuyên khoa.
        // UC: TestCaseWorkSchedule
        public async Task<List<DTO_DoctorResponse>> GetDoctorsBySpecialtyId(string specialtyId)
        {
            string nameProc = "sp_GetDoctorsBySpecialtyId";
            var doctors = new List<DTO_DoctorResponse>();

            using (var conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand(nameProc, conn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                cmd.Parameters.Add("@SpecialtyId", SqlDbType.NVarChar).Value = specialtyId;

                await conn.OpenAsync();

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        doctors.Add(new DTO_DoctorResponse
                        {
                            DoctorId = reader["DoctorId"]?.ToString() ?? "",
                            DoctorName = reader["DoctorName"]?.ToString() ?? ""
                        });
                    }
                }
            }
            return doctors;
        }
    }
}
