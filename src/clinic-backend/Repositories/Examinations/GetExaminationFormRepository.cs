using Dtos.Examinations;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Examinations
{
    public class GetExaminationFormRepository
    {
        private readonly string _connectionString;

        public GetExaminationFormRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                                ?? throw new InvalidOperationException("Connection string không tìm thấy.");
        }

        public async Task<DTO_ExaminationFormResponse?> GetExaminationForm(string formId, int userId, string roleId)
        {
            DTO_ExaminationFormResponse? data = null;
            string nameProc = "sp_GetExaminationForm";

            using (var conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand(nameProc, conn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@FormId", formId);
                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@RoleId", roleId);

                await conn.OpenAsync();

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        data = new DTO_ExaminationFormResponse
                        {
                            FormId = reader["FormId"].ToString() ?? string.Empty,
                            FullName = reader["FullName"].ToString() ?? string.Empty,
                            DoctorName = reader["DoctorName"].ToString() ?? string.Empty,
                            Diagnosis = reader["Diagnosis"].ToString() ?? string.Empty,
                            LabTestRequest = reader["LabTestRequest"] != DBNull.Value ? reader["LabTestRequest"].ToString() : null,
                            LabTestResult = reader["LabTestResult"] != DBNull.Value ? reader["LabTestResult"].ToString() : null
                        };

                        if (await reader.NextResultAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                data.Medicines.Add(new DTO_PrescriptionDetailResponse
                                {
                                    MedicineName = reader["MedicineName"].ToString() ?? string.Empty,
                                    Dosage = reader["Dosage"].ToString() ?? string.Empty,
                                    PrescribedQuantity = reader["PrescribedQuantity"] != DBNull.Value ? Convert.ToInt32(reader["PrescribedQuantity"]) : 0
                                });
                            }
                        }
                    }
                }
            }
            return data;
        }
    }
}
