using Dtos;
using Entities;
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
    public class PatientRecordRepository 
    {
        private readonly string connectionString;
        public PatientRecordRepository()
        {
            connectionString = string.Empty;
        }

        public PatientRecordRepository(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection")
                                ?? throw new InvalidOperationException("Connection string không tìm thấy");
        }
        public virtual async Task SavePatientInfo(DTO_SavePatientInfoRequest request)
        {
            string nameProc = "sp_savePatientInfo";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand(nameProc, conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = request.Id;
                    cmd.Parameters.Add("@FullName", SqlDbType.NVarChar, 50).Value = request.FullName;
                    cmd.Parameters.Add("@PhoneNumber", SqlDbType.NVarChar, 15).Value = request.PhoneNumber;
                    cmd.Parameters.Add("@MedicalHistory", SqlDbType.NVarChar, 100).Value = request.MedicalHistory;
                    cmd.Parameters.Add("@Gender", SqlDbType.NVarChar, 5).Value = request.Gender;
                    cmd.Parameters.Add("@Address", SqlDbType.NVarChar, 100).Value = request.Address;
                    cmd.Parameters.Add("@DateOfBirth", SqlDbType.Date).Value = request.DateOfBirth;
                    cmd.Parameters.Add("@Allergies", SqlDbType.NVarChar, 100).Value = request.Allergies;
                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = request.Email;

                    await conn.OpenAsync();
                    await cmd.ExecuteNonQueryAsync();
                }
            }
            catch (SqlException)
            {
                throw;
            }
        }

           public virtual async Task<int?> CreatePatientRecord(int userId, bool isActive)
           {
                string nameProc = "sp_createPatientRecord";
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand(nameProc, conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                    cmd.Parameters.Add("@isActive", SqlDbType.Bit).Value = isActive;

                    await conn.OpenAsync();
                    var result = await cmd.ExecuteScalarAsync();

                    if (result != null && result != DBNull.Value)
                    {
                        return Convert.ToInt32(result);
                    }

                    return null;
                }
            }
            catch (SqlException)
            {
                throw;
            }
        }

        //    public List<(string RecordId, DateTime CreatedDate, DTO_Patient patientInfo)> getPatientRecord(int userId)
        //    {
        //        var record = new List<(string, DateTime, DTO_Patient)>();

        //        try
        //        {
        //            _conn.Open();

        //            string nameProc = "sp_GetPatientRecord";
        //            SqlCommand cmd = new SqlCommand(nameProc, _conn);
        //            cmd.CommandType = CommandType.StoredProcedure;

        //            cmd.Parameters.AddWithValue("@UserId", userId);

        //            SqlDataReader reader = cmd.ExecuteReader();

        //            while (reader.Read())
        //            {
        //                var patientInfo = new DTO_Patient
        //                {
        //                    Id = Convert.ToInt32(reader["Id"]),
        //                    PatientId = reader["PatientId"].ToString(),
        //                    FullName = reader["FullName"].ToString(),
        //                    Email = reader["Email"].ToString(),
        //                    PhoneNumber = reader["PhoneNumber"].ToString(),
        //                    MedicalHistory = reader["MedicalHistory"] as string,
        //                    Allergies = reader["Allergies"] as string,
        //                    Gender = reader["Gender"].ToString(),
        //                    Address = reader["Address"].ToString(),
        //                    DateOfBirth = DateOnly.FromDateTime(Convert.ToDateTime(reader["DateOfBirth"]))
        //                };

        //                record.Add((
        //                    reader["RecordId"].ToString(),
        //                    Convert.ToDateTime(reader["CreatedDate"]),
        //                    patientInfo));
        //            }
        //        }
        //        catch (SqlException ex)
        //        {
        //            return null;
        //        }
        //        finally
        //        {
        //            _conn.Close();
        //        }
        //        return record;
        //    }

        //    public bool deletePatientRecord(int userId)
        //    {
        //        try
        //        {
        //            _conn.Open();
        //            SqlCommand cmd = new SqlCommand("sp_deletePatientRecord", _conn);
        //            cmd.CommandType = CommandType.StoredProcedure;

        //            cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;

        //            if (cmd.ExecuteNonQuery() > 0)
        //            {
        //                return true;
        //            }
        //        }
        //        catch (SqlException ex)
        //        {
        //            return false;
        //        }
        //        finally
        //        {
        //            _conn.Close();
        //        }
        //        return false;
        //    }
    }
}
