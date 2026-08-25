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
        public AuthenticationRepository()
        {
            connectionString = string.Empty;
        }
        public AuthenticationRepository(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection")
                                ?? throw new InvalidOperationException("Connection string không tìm thấy");
        }
        // FR-02: Đăng ký tài khoản.
        // UC: TestCaseRegister
        public virtual void Register(DTO_RegisterRequest request)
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
                    cmd.Parameters.Add("@RoleId", SqlDbType.NVarChar, 10).Value = DTO_Role.UserRole.Patient;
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

        // FR-01: Đăng nhập.
        // UC: TestCaseLogin
        public virtual DTO_UserInfo? Login(DTO_LoginRequest request)
        {
            string nameProc = "sp_Login";
            DTO_UserInfo? userInfo = null;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand(nameProc, conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@AccountIdentifier", SqlDbType.NVarChar, 100).Value = request.Username;

                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            userInfo = new DTO_UserInfo()
                            {
                                Id = (int)reader["Id"],
                                Username = reader["Username"]?.ToString() ?? "",
                                Password = reader["Password"]?.ToString() ?? "",
                                RoleId = reader["RoleId"]?.ToString() ?? "",
                                isActive = (bool)reader["isActive"]
                            };
                        }
                    }
                }
                return userInfo;
            }
            catch (SqlException)
            {
                throw;
            }
        }

        // FR-03: Cập nhật mật khẩu.
        // UC: TestCaseManagementAccount
        public virtual void UpdatePassword(int id, string hashedPassword, out string username)
        {
            string nameProc = "sp_updatePassword";
            username = string.Empty;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand(nameProc, conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                    cmd.Parameters.Add("@Password", SqlDbType.NVarChar, 100).Value = hashedPassword;

                    conn.Open();

                    var result = cmd.ExecuteScalar();

                    if (result != null)
                    {
                        username = result.ToString() ?? "";
                    }
                }
            }
            catch (SqlException)
            {
                throw;
            }
        }

        // FR-04: Xóa tài khoản.
        // UC: TestCaseManagementAccount
        public virtual void DeleteAccount(int id, bool isActive)
        {
            string nameProc = "sp_deleteAccount";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand(nameProc, conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                    cmd.Parameters.Add("@isActive", SqlDbType.Bit).Value = isActive;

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
