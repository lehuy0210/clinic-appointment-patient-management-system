using Dtos.Dashboard;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Dashboard
{
    public class GetDashboardRepository
    {
        private readonly string _connectionString;

        public GetDashboardRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                                ?? throw new InvalidOperationException("Connection string không tìm thấy");
        }

        // FR-11: Xem bảng điều khiển và báo cáo.
        // UC: TestCaseManagementAccount
        public async Task<DTO_DashboardResponse> GetDashboardMetrics(DTO_DashboardFilter filter)
        {
            var response = new DTO_DashboardResponse();
            string nameProc = "sp_GetDashboardMetrics";

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand(nameProc, conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@StartDate", filter.StartDate);
                cmd.Parameters.AddWithValue("@EndDate", filter.EndDate);
                cmd.Parameters.AddWithValue("@DoctorId", string.IsNullOrEmpty(filter.DoctorId) ? DBNull.Value : (object)filter.DoctorId);
                cmd.Parameters.AddWithValue("@SpecialtyId", string.IsNullOrEmpty(filter.SpecialtyId) ? DBNull.Value : (object)filter.SpecialtyId);

                await conn.OpenAsync();
                using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        response.TotalExams = Convert.ToInt32(reader["TotalExams"]);
                        response.NoShowRate = Convert.ToDouble(reader["NoShowRate"]);
                        response.ReturnRate = Convert.ToDouble(reader["ReturnRate"]);
                    }

                    if (await reader.NextResultAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            response.ChartData.Add(new DTO_ChartItem
                            {
                                ExamDate = reader["ExamDate"]?.ToString() ?? "",
                                ExamCount = Convert.ToInt32(reader["ExamCount"])
                            });
                        }
                    }

                    if (await reader.NextResultAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            response.Doctors.Add(new DTO_FilterOption
                            {
                                Id = reader["DoctorId"]?.ToString() ?? "",
                                Name = reader["DoctorName"]?.ToString() ?? ""
                            });
                        }
                    }

                    if (await reader.NextResultAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            response.Specialties.Add(new DTO_FilterOption
                            {
                                Id = reader["SpecialtyId"]?.ToString() ?? "",
                                Name = reader["SpecialtyName"]?.ToString() ?? ""
                            });
                        }
                    }
                }
            }
            return response;
        }
    }
}
