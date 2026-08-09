using DTO;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class DAL_ManageAccount: DBConnect,IAccountDAL
    {

        public string GenerateNewId(string roleId, string prefix)
        {
            string newId = prefix + "-01";

            try
            {
                _conn.Open();
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = _conn;
                cmd.CommandType = CommandType.Text;

                cmd.CommandText = "SELECT TOP 1 Id FROM [User] WHERE RoleId = @RoleId ORDER BY Id DESC";
                cmd.Parameters.AddWithValue("@RoleId", roleId);

                object result = cmd.ExecuteScalar();

                if (result != null)
                {
                    string lastId = result.ToString();

                    if (string.IsNullOrEmpty(lastId))
                    {
                        return prefix + "-01";
                    }

                    string numberOnly = lastId.Replace(prefix + "-", "");

                    int nextNumber = int.Parse(numberOnly) + 1;

                    return prefix + "-" + nextNumber.ToString("D2");
                }
            }
            catch (SqlException ex)
            {

            }
            finally
            {
                _conn.Close();
            }

            return newId;
        }

        public bool insertAccount(DTO_User user)
        {
            try
            {
                _conn.Open();

                SqlCommand cmd = new SqlCommand();
                cmd.Connection = _conn;
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Username", user.Username);
                cmd.Parameters.AddWithValue("@Password", user.Password);
                cmd.Parameters.AddWithValue("@RoleId", user.RoleId);
                cmd.Parameters.AddWithValue("@IsActive", user.isActive);

                if (user is DTO_Admin admin)
                {
                    cmd.CommandText = "sp_InsertAdmin";
                    cmd.Parameters.AddWithValue("@AdminId", admin.AdminId);
                    cmd.Parameters.AddWithValue("@AdminName", admin.AdminName);
                }
                else if(user is DTO_Doctor doctor )
                {
                    cmd.CommandText = "sp_InsertDoctor";
                    cmd.Parameters.AddWithValue("@DoctorId", doctor.DoctorId);
                    cmd.Parameters.AddWithValue("@DoctorName", doctor.DoctorName);
                }
                else if(user is DTO_Receptionist receptionist)
                {
                    cmd.CommandText = "sp_InsertReceptionist";
                    cmd.Parameters.AddWithValue("@ReceptionistId", receptionist.ReceptionistId);
                    cmd.Parameters.AddWithValue("@ReceptionistName", receptionist.ReceptionistName);
                }

                if(cmd.ExecuteNonQuery() > 0)
                {
                    return true;
                }

                return false;

            }
            catch(SqlException ex)
            {
                return false;
            }
            finally
            {
                _conn.Close();
            }
        }

    }
}
