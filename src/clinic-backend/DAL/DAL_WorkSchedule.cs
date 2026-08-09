using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace DAL
{
    public class DAL_WorkSchedule : DBConnect
    {
        public bool registerSpecialty(int userId, string specialtyId)
        {
            try
            {
                _conn.Open();

                string nameProc = "sp_registerSpecialty";
                SqlCommand cmd = new SqlCommand(nameProc, _conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@specialtyId", specialtyId);

                if(cmd.ExecuteNonQuery() > 0)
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
    }
}
