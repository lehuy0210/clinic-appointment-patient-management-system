using Dtos;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories
{
    public class AuthenticationRepository
    {
        private readonly string connectionString;
        public AuthenticationRepository(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection")
                                ?? throw new InvalidOperationException("Connection string không tìm thấy");
        }
        public void Register(DTO_RegisterRequest request)
        {
            string nameProc = "sp_Register";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand(nameProc, conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 100).Value = request.Username;
                    cmd.Parameters.Add("@Password", SqlDbType.NVarChar, 100).Value = request.Password;
                    cmd.Parameters.Add("@RoleId", SqlDbType.NVarChar, 10).Value = request.RoleId;
                    cmd.Parameters.Add("@isActive", SqlDbType.Bit).Value = request.isActive;

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException)
            {
                throw;
            }
        }
        
    }
}
