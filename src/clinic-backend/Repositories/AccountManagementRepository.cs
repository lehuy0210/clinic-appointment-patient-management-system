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

        // FR-04: Quản lý tài khoản.
        // UC: TestCaseManagementAccount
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
                cmd.Parameters.AddWithValue("@Email", request.Email);

                conn.Open();
                object result = cmd.ExecuteScalar();

                return Convert.ToInt32(result);
            }
        }

        // FR-04: Xem danh sách tài khoản đang hoạt động.
        // UC: TestCaseManagementAccount
        public async Task<List<DTO_UserListItemResponse>> GetUsersIsActiveListAsync()
        {
            string nameProc = "sp_GetUsersIsActiveList";
            var list = new List<DTO_UserListItemResponse>();

            using (var conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(nameProc, conn);
                cmd.CommandType = CommandType.StoredProcedure;

                await conn.OpenAsync();

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        list.Add(new DTO_UserListItemResponse
                        {
                            Id = reader["Id"] != DBNull.Value ? Convert.ToInt32(reader["Id"]) : 0,
                            Username = reader["Username"]?.ToString() ?? "",
                            Email = reader["Email"]?.ToString() ?? "",
                            RoleId = reader["RoleId"]?.ToString() ?? "",
                            RoleName = reader["RoleName"]?.ToString() ?? "",
                            IsActive = reader["IsActive"] != DBNull.Value && Convert.ToBoolean(reader["IsActive"]),
                            FullName = reader["FullName"]?.ToString() ?? ""
                        });
                    }
                }
            }
            return list;
        }

    }
}
