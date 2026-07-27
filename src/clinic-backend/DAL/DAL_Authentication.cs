using DTO;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;

namespace DAL
{
    public class DAL_Authentication : DBConnect
    {
        public bool Register(DTO_User user)
        {
            try
            {
                _conn.Open();

                string nameProc = "sp_Register";
                SqlCommand cmd = new SqlCommand(nameProc, _conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@TenDangNhap", SqlDbType.NVarChar, 100).Value = user.Username;
                cmd.Parameters.Add("@MatKhau", SqlDbType.NVarChar, 100).Value = user.Password;
                cmd.Parameters.Add("@MaVaiTro", SqlDbType.NVarChar, 10).Value = user.RoleId;
                cmd.Parameters.Add("@KichHoat", SqlDbType.Bit).Value = user.isActive;

                if (cmd.ExecuteNonQuery() > 0)
                {
                    return true;
                }
            }
            catch (SqlException ex)
            {
                return false;
            }

            finally
            {

                _conn.Close();
            }

            return false;
        }


        public DTO_User Login(string userNameOrPhone)
        {
            DTO_User user = null;
            try
            {
                _conn.Open();

                string nameProc = "sp_getUserInfo";
                SqlCommand cmd = new SqlCommand(nameProc, _conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@AccountIdentifier", userNameOrPhone);

                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    user = new DTO_User();
                    user.Id = Convert.ToInt32(dr["Id"]);
                    user.Username = dr["Username"].ToString();
                    user.Password = dr["Password"].ToString();
                    user.RoleId = dr["RoleId"].ToString();
                    user.isActive = Convert.ToBoolean(dr["isActive"]);
                }

                return user;
            }
            catch (SqlException ex)
            {
                return null;
            }
            finally
            {
                _conn.Close();
            }
        }

        public bool updatePassword(int id, string newPassword)
        {
            try
            {
                _conn.Open();

                string nameProc = "sp_updatePassword";
                SqlCommand cmd = new SqlCommand(nameProc,_conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                cmd.Parameters.Add("@Password", SqlDbType.NVarChar, 100).Value = newPassword;

                if (cmd.ExecuteNonQuery() > 0)
                {
                    return true;
                }

            }
            catch(SqlException ex)
            {
                return false;
            }
            finally
            {
                _conn.Close();
            }
            return false;
        }

        public bool deleteAccount(int id, bool isActive)
        {
            try
            {
                _conn.Open();

                string tenProc = "sp_deleteAccount";
                SqlCommand cmd = new SqlCommand(tenProc, _conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                cmd.Parameters.Add("@isActive", SqlDbType.Bit).Value = isActive;

                if (cmd.ExecuteNonQuery() > 0)
                {
                    return true;
                }


            }
            catch (SqlException ex)
            {
                return false;
            }
            finally
            {
                _conn.Close();
            }
            return false;
        }

        public bool restoreAccount(int id, bool isActive)
        {
            try
            {
                _conn.Open();

                string tenProc = "sp_restoreAccount";
                SqlCommand cmd = new SqlCommand(tenProc, _conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                cmd.Parameters.Add("@isActive", SqlDbType.Bit).Value = isActive;

                if (cmd.ExecuteNonQuery() > 0)
                {
                    return true;
                }


            }
            catch (SqlException ex)
            {
                return false;
            }
            finally
            {
                _conn.Close();
            }
            return false;
        }
    }
}
