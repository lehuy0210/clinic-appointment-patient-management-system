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
        // FR-07: Cập nhật thông tin hồ sơ bệnh nhân.
        // UC: TestCasePatientRecord
        public virtual async Task SavePatientInfo(int Id, DTO_SavePatientInfoRequest request)
        {
            string nameProc = "sp_savePatientInfo";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand(nameProc, conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = Id;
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

        // FR-08: Tạo hồ sơ khám.
        // UC: TestCasePatientRecord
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

        // FR-09: Xem hồ sơ khám.
        // UC: TestCaseGetPatientRecord
        public virtual async Task<PatientRecordEntity> GetPatientRecordAsync(int userId)
        {
            string nameProc = "sp_GetPatientRecord";
            PatientRecordEntity result = null!;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(nameProc, conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@UserId", userId);

                await conn.OpenAsync();

                using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        result = new PatientRecordEntity
                        {
                            RecordId = Convert.ToString(reader["RecordId"]) ?? "",
                            CreatedDate = Convert.ToDateTime(reader["CreatedDate"]),
                            Id = Convert.ToInt32(reader["Id"]),
                            PatientId = Convert.ToString(reader["PatientId"]) ?? "",
                            FullName = Convert.ToString(reader["FullName"]) ?? "",
                            Email = Convert.ToString(reader["Email"]) ?? "",
                            PhoneNumber = Convert.ToString(reader["PhoneNumber"]) ?? "",
                            MedicalHistory = Convert.ToString(reader["MedicalHistory"]) ?? "",
                            Allergies = Convert.ToString(reader["Allergies"]) ?? "",
                            Gender = Convert.ToString(reader["Gender"]) ?? "",
                            Address = Convert.ToString(reader["Address"]) ?? "",
                            DateOfBirth = reader.GetFieldValue<DateOnly>(reader.GetOrdinal("DateOfBirth"))
                        };
                    }
                }
            }
            return result;
        }

        // FR-08: Xóa hồ sơ khám.
        // UC: TestCasePatientRecord
        public virtual async Task DeletePatientRecord(int userId)
        {
            string nameProc = "sp_deletePatientRecord";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(nameProc, conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;

                await conn.OpenAsync();
                await cmd.ExecuteNonQueryAsync();
            }
        }
    }
}
