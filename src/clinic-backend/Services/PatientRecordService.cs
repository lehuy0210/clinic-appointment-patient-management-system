using Dtos;
using Entities;
using Microsoft.Data.SqlClient;
using Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class PatientRecordService
    {
        private readonly PatientRecordRepository _patientRecordRepository;

        public PatientRecordService(PatientRecordRepository patientRecordRepository)
        {
            _patientRecordRepository = patientRecordRepository;
        }
        public async Task SavePatientInfo(DTO_SavePatientInfoRequest request)
        {
            await _patientRecordRepository.SavePatientInfo(request);
        }

        public async Task<int?> CreatePatientRecord(DTO_CreatePatientRecordRequest request)
        {
            return await _patientRecordRepository.CreatePatientRecord(request.Id, request.IsActive);
        }

        public async Task<DTO_PatientRecordResponse?> GetPatientRecord(int userId)
        {
            var entity = await _patientRecordRepository.GetPatientRecordAsync(userId);

            DateTime utcDate = DateTime.SpecifyKind(entity.CreatedDate, DateTimeKind.Utc);
            TimeSpan vnOffset = TimeSpan.FromHours(7);

            return new DTO_PatientRecordResponse
            {
                RecordId = entity.RecordId,
                CreatedDate = new DateTimeOffset(utcDate).ToOffset(vnOffset),
                PatientId = entity.PatientId,
                Id = entity.Id,
                FullName = entity.FullName,
                Email = entity.Email,
                PhoneNumber = entity.PhoneNumber,
                MedicalHistory = entity.MedicalHistory,
                Gender = entity.Gender,
                Address = entity.Address,
                DateOfBirth = entity.DateOfBirth, 
                Allergies = entity.Allergies
            };
        }

        //public bool deletePatientRecord(int userId, out string message)
        //{
        //    bool result = dalSystem.deletePatientRecord(userId);

        //    if (result)
        //    {
        //        message = "Xóa hồ sơ khám thành công";
        //        return true;
        //    }
        //    else
        //    {
        //        message = "Xóa hồ sơ thất bại";
        //        return false;
        //    }
        //}
    }
}
