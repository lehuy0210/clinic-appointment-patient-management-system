using Dtos;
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
    public class AccountManagementRepository 
    {
        private readonly string connectionString;
        public AccountManagementRepository()
        {
            connectionString = string.Empty;
        }

        public AccountManagementRepository(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection")
                                ?? throw new InvalidOperationException("Connection string không tìm thấy");
        }

        public virtual int InsertAccount(DTO_InsertAccountRequest request, string hashedPassword, string roleId)
        {
            string nameProc = "sp_insertAccount";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(nameProc, conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Username", request.Username);
                cmd.Parameters.AddWithValue("@Password", hashedPassword); 
                cmd.Parameters.AddWithValue("@RoleId", roleId);
                cmd.Parameters.AddWithValue("@IsActive", true); 
                cmd.Parameters.AddWithValue("@FullName", request.FullName);

                conn.Open();
                object result = cmd.ExecuteScalar();

                return Convert.ToInt32(result);
            }
        }

    }
}
