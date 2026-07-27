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
    public class DAL_PatientRecord : DBConnect
    {
        public bool savePatientInfo(DTO_Patient profile)
        {
            try
            {
                _conn.Open();

                string nameProc = "sp_savePatientInfo";
                SqlCommand cmd = new SqlCommand(nameProc, _conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = profile.Id;
                cmd.Parameters.Add("@PatientId", SqlDbType.NVarChar, 10).Value = profile.PatientId;
                cmd.Parameters.Add("@FullName", SqlDbType.NVarChar, 50).Value = profile.FullName;
                cmd.Parameters.Add("@PhoneNumber", SqlDbType.NVarChar, 15).Value = profile.PhoneNumber;
                cmd.Parameters.Add("@MedicalHistory", SqlDbType.NVarChar, 100).Value = profile.MedicalHistory;
                cmd.Parameters.Add("@Gender", SqlDbType.NVarChar, 5).Value = profile.Gender;
                cmd.Parameters.Add("@Address", SqlDbType.NVarChar, 100).Value = profile.Address;
                cmd.Parameters.Add("@DateOfBith", SqlDbType.Date).Value = profile.DateOfBirth;
                cmd.Parameters.Add("@Allergies", SqlDbType.NVarChar, 100).Value = profile.Allergies;
                cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = profile.Email;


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


        public bool checkPatientRecordExists(string patientId)
        {
            try
            {
                _conn.Open();

                string query = "SELECT COUNT(*) FROM dbo.fn_ListPatientRecord(@PatientId)";

                SqlCommand cmd = new SqlCommand(query, _conn);
                cmd.CommandType = CommandType.Text;

                cmd.Parameters.Add("@PatientId", SqlDbType.NVarChar, 10).Value = patientId;

                int count = (int)cmd.ExecuteScalar();

                if (count > 0)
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

            public bool createPatientRecord(string recordId, string patientId)
            {
                try
                {
                    _conn.Open();

                    SqlCommand cmd = new SqlCommand("sp_LapHoSoKham", _conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@RecordId", SqlDbType.NVarChar, 10).Value = recordId;
                    cmd.Parameters.Add("@PatientId", SqlDbType.NVarChar, 10).Value = patientId];
                    cmd.Parameters.Add("@isActive", SqlDbType.Bit).Value = true;

                    cmd.ExecuteNonQuery();
                    return true;
                }
                catch (SqlException ex)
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
