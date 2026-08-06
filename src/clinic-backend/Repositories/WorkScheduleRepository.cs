using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories
{
    public class WorkScheduleRepository
    {
        private readonly string connectionString;
        public WorkScheduleRepository()
        {
            connectionString = string.Empty;
        }

        public WorkScheduleRepository(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection")
                                ?? throw new InvalidOperationException("Connection string không tìm thấy");
        }
        public void RegisterSpecialty(int userId, string specialtyId)
        {
            string nameProc = "sp_registerSpecialty";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(nameProc, conn);
                cmd.CommandType = CommandType.StoredProcedure;


                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@specialtyId", specialtyId);

                conn.Open();
                cmd.ExecuteNonQuery();
            }


        }
    }
}
