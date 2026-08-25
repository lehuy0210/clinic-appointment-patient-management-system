using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Repositories.Examinations
{
    public class CreateExaminationFormRepository
    {
        private readonly string _connectionString;

        public CreateExaminationFormRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                                ?? throw new InvalidOperationException("Connection string không tìm thấy");
        }

        // FR-15: Ghi phiếu khám.
        // UC: TestCaseCreateExaminationForm
        public virtual async Task<string> CreateExaminationForm(string appointmentId, string diagnosis, string? labTestRequest, string? labTestResult, int currentUserId)
        {
            string nameProc = "sp_CreateExaminationForm";

            using (var conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand(nameProc, conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@AppointmentId", SqlDbType.NVarChar, 10).Value = appointmentId;
                cmd.Parameters.Add("@Diagnosis", SqlDbType.NVarChar, 100).Value = diagnosis;

                cmd.Parameters.Add("@LabTestRequest", SqlDbType.NVarChar, 100).Value = string.IsNullOrEmpty(labTestRequest) ? DBNull.Value : labTestRequest;
                cmd.Parameters.Add("@LabTestResult", SqlDbType.NVarChar, 100).Value = string.IsNullOrEmpty(labTestResult) ? DBNull.Value : labTestResult;

                cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = currentUserId;

                var outputParam = new SqlParameter("@NewFormId", SqlDbType.NVarChar, 10)
                {
                    Direction = ParameterDirection.Output
                };

                cmd.Parameters.Add(outputParam);

                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();

                return outputParam.Value?.ToString() ?? string.Empty;
            }
        }
    }
}
