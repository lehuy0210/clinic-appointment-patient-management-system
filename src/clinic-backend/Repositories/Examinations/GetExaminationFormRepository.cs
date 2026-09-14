using Dtos.Examinations;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Examinations
{
    public class GetExaminationFormRepository
    {
        private readonly string _connectionString;

        public GetExaminationFormRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                                ?? throw new InvalidOperationException("Connection string không tìm thấy.");
        }

        // FR-17: Xem phiếu khám.
        // UC: TestCaseGetExaminationForm
        public async Task<DTO_ExaminationFormResponse?> GetExaminationForm(string formId, int userId, string roleId)
        {
            DTO_ExaminationFormResponse? data = null;
            string nameProc = "sp_GetExaminationForm";

            using (var conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand(nameProc, conn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@FormId", formId);
                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@RoleId", roleId);

                await conn.OpenAsync();

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        data = new DTO_ExaminationFormResponse
                        {
                            FormId = reader["FormId"].ToString() ?? string.Empty,
                            FullName = reader["FullName"].ToString() ?? string.Empty,
                            DoctorName = reader["DoctorName"].ToString() ?? string.Empty,
                            Diagnosis = reader["Diagnosis"].ToString() ?? string.Empty,
                            LabTestRequest = reader["LabTestRequest"] != DBNull.Value ? reader["LabTestRequest"].ToString() : null,
                            LabTestResult = reader["LabTestResult"] != DBNull.Value ? reader["LabTestResult"].ToString() : null
                        };

                        if (await reader.NextResultAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                data.Medicines.Add(new DTO_PrescriptionDetailResponse
                                {
                                    MedicineName = reader["MedicineName"].ToString() ?? string.Empty,
                                    Dosage = reader["Dosage"].ToString() ?? string.Empty,
                                    PrescribedQuantity = reader["PrescribedQuantity"] != DBNull.Value ? Convert.ToInt32(reader["PrescribedQuantity"]) : 0
                                });
                            }
                        }
                    }
                }
            }
            return data;
        }

        // FR-17: Xem danh sách phiếu khám.
        // UC: TestCaseGetExaminationForm
        public async Task<List<DTO_ExaminationFormListItemResponse>> GetAllExaminationForms(int userId, string roleId)
        {
            string nameProc = "sp_GetAllExaminationForms";
            var list = new List<DTO_ExaminationFormListItemResponse>();

            using (var conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand(nameProc, conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                cmd.Parameters.Add("@RoleId", SqlDbType.NVarChar).Value = roleId;

                await conn.OpenAsync();

                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        list.Add(new DTO_ExaminationFormListItemResponse
                        {
                            FormId = reader["FormId"]?.ToString() ?? "",
                            FullName = reader["FullName"]?.ToString() ?? "",
                            DoctorName = reader["DoctorName"]?.ToString() ?? "",

                            ExaminationDate = reader["ExaminationDate"] != DBNull.Value
                                ? Convert.ToDateTime(reader["ExaminationDate"])
                                : (DateTime?)null,

                            Status = reader["Status"]?.ToString() ?? "Hoàn thành"
                        });
                    }
                }
            }
            return list;
        }

        // FR-17: Xem lịch sử phiếu khám.
        // UC: TestCaseGetExaminationForm
        public async Task<IEnumerable<DTO_HistoryExaminationFormList>> GetHistoryByAppointmentId(string appointmentId, int userId)
        {
            var examDictionary = new Dictionary<string, DTO_HistoryExaminationFormList>();

            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                using (var command = new SqlCommand("sp_GetExaminationDetailsByAppointmentId", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@AppointmentId", appointmentId);
                    command.Parameters.AddWithValue("@UserId", userId);

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            string formId = reader["FormId"].ToString() ?? string.Empty;

                            if (!examDictionary.TryGetValue(formId, out var currentExam))
                            {
                                currentExam = new DTO_HistoryExaminationFormList
                                {
                                    FormId = formId,
                                    AppointmentId = reader["AppointmentId"].ToString() ?? string.Empty,
                                    ExaminationDate = reader["ExaminationDate"] != DBNull.Value
                                        ? Convert.ToDateTime(reader["ExaminationDate"]).ToString("dd/MM/yyyy")
                                        : string.Empty,
                                    Diagnosis = reader["Diagnosis"] != DBNull.Value ? reader["Diagnosis"].ToString() ?? string.Empty : string.Empty,
                                    LabTestRequest = reader["LabTestRequest"] != DBNull.Value ? reader["LabTestRequest"].ToString() ?? string.Empty : string.Empty,
                                    LabTestResult = reader["LabTestResult"] != DBNull.Value ? reader["LabTestResult"].ToString() ?? string.Empty : string.Empty,
                                    Medicines = new List<DTO_MedicineDetail>()
                                };
                                examDictionary.Add(formId, currentExam);
                            }

                            if (reader["MedicineName"] != DBNull.Value)
                            {
                                var medicine = new DTO_MedicineDetail
                                {
                                    MedicineName = reader["MedicineName"].ToString() ?? string.Empty,
                                    Dosage = reader["Dosage"] != DBNull.Value ? reader["Dosage"].ToString() ?? string.Empty : string.Empty,
                                    PrescribedQuantity = reader["PrescribedQuantity"] != DBNull.Value ? Convert.ToInt32(reader["PrescribedQuantity"]) : 0
                                };

                                currentExam.Medicines.Add(medicine);
                            }
                        }
                    }
                }
            }

            return examDictionary.Values;
        }
    }
}
