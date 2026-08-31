using Dtos.Prescriptions;
using Entities;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Prescriptions
{
    public class CreatePrescriptionRepository
    {
        private readonly string _connectionString;

        public CreatePrescriptionRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                                ?? throw new InvalidOperationException("Connection string không tìm thấy");
        }

        // FR-16: Kê đơn thuốc.
        // UC: TestCaseCreatePrescription
        public virtual async Task CreatePrescription(string formId, int userId, List<DTO_PrescriptionDetailRequest> medicines)
        {
            DataTable dtMedicines = new DataTable();
            dtMedicines.Columns.Add("MedicineId", typeof(string));
            dtMedicines.Columns.Add("Dosage", typeof(string));
            dtMedicines.Columns.Add("PrescribedQuantity", typeof(int));

            foreach (var item in medicines)
            {
                dtMedicines.Rows.Add(item.MedicineId, item.Dosage, item.PrescribedQuantity);
            }

            string nameProc = "sp_CreatePrescription";

            using (var conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand(nameProc, conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@FormId", formId);
                cmd.Parameters.AddWithValue("@UserId", userId);

                SqlParameter tvpParam = cmd.Parameters.AddWithValue("@Medicines", dtMedicines);
                tvpParam.SqlDbType = SqlDbType.Structured;
                tvpParam.TypeName = "dbo.PrescriptionDetailType";

                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
        }

    }
}
