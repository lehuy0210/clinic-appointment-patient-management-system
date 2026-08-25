using Dtos.Medicines;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Medicines
{
    public class GetMedicineListRepository
    {
        private readonly string _connectionString;

        public GetMedicineListRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                                ?? throw new InvalidOperationException("Connection string không tìm thấy");
        }

        // FR-16: Xem danh mục thuốc.
        // UC: TestCaseCreatePrescription
        public async Task<List<DTO_MedicineResponse>> GetMedicineList()
        {
            string nameProc = "sp_GetMedicineList";
            var medicines = new List<DTO_MedicineResponse>();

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
                            medicines.Add(new DTO_MedicineResponse
                            {
                                MedicineId = reader["MedicineId"]?.ToString() ?? "",
                                MedicineName = reader["MedicineName"]?.ToString() ?? "",
                                StockQuantity = reader["StockQuantity"] != DBNull.Value
                                    ? Convert.ToInt32(reader["StockQuantity"])
                                    : 0
                            });
                        }
                    }
                }
            }
            return medicines;
        }
    }
}
