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
    public class GetSpecialtyRepository
    {
        private readonly string _connectionString;

        public GetSpecialtyRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                                ?? throw new InvalidOperationException("Connection string không tìm thấy");
        }

        // FR-05: Xem danh sách chuyên khoa.
        // UC: TestCaseWorkSchedule
        public async Task<List<DTO_SpecialtyResponse>> GetSpecialtyList()
        {
            string nameProc = "sp_GetSpecialtyList";
            var specialties = new List<DTO_SpecialtyResponse>();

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
                            specialties.Add(new DTO_SpecialtyResponse
                            {
                                SpecialtyId = reader["SpecialtyId"]?.ToString() ?? "",
                                SpecialtyName = reader["SpecialtyName"]?.ToString() ?? ""
                            });
                        }
                    }
                }
            }
            return specialties;
        }
    }
}
