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

        //public List<(string RecordId, DateTime CreatedDate, DTO_Patient PatientInfo)> getPatientRecord(int userId)
        //{
        //    var result = dalSystem.getPatientRecord(userId);

        //    return result;
        //}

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
