using DAL;
using DTO;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class BLL_PatientRecord
    {
        DAL_PatientRecord dalSystem = new DAL_PatientRecord();
        public bool savePatientInfo(DTO_Patient profile, out string message)
        {
            message = "";

            if (string.IsNullOrWhiteSpace(profile.FullName))
            {
                message = "Họ và tên không được để trống";
                return false;
            }

            if (string.IsNullOrWhiteSpace(profile.Address))
            {
                message = "Địa chỉ không được để trống";
                return false;
            }

            if (string.IsNullOrWhiteSpace(profile.PhoneNumber))
            {
                message = "Số điện thoại không được để trống";
                return false;
            }

            if (profile.PhoneNumber.Length > 11 || char.IsDigit(profile.PhoneNumber, 0) == false)
            {
                message = "Số điện thoại không hợp lệ";
                return false;
            }

            if (string.IsNullOrWhiteSpace(profile.Email))
            {
                message = "Email không được để trống";
                return false;
            }

            if (profile.Email.Contains("@") == false)
            {
                message = "Email không hợp lệ";
                return false;
            }

            string id = "BN-" + profile.Id.ToString();
            profile.PatientId = id;

            bool result = dalSystem.savePatientInfo(profile);

            if (result == true)
            {
                message = "Lưu thông tin thành công";
                return true;
            }
            else
            {
                message = "Lưu thông tin thất bại";
                return false;
            }

        }

        public bool createPatientRecord(string id, out string message)
        {
                message = "";

                string patientId = "BN-" + id.Trim();
                string recordId = "HS-" + id.Trim();

                bool resultInfo = dalSystem.checkPatientRecordExists(patientId);

            if (resultInfo == false)
            {
                bool result = dalSystem.createPatientRecord(recordId, patientId);

                if (result == true)
                {
                    message = "Lập hồ sơ khám thành công";
                    return true;
                }
            }
            else
            {
                message = "Hồ sơ đã tồn tại";
                return false;
            }

            return false;
        }

        public List<(string RecordId, DateTime CreatedDate, DTO_Patient PatientInfo)> getPatientRecord(int userId)
        {
            var result = dalSystem.getPatientRecord(userId);

            return result;
        }

        public bool deletePatientRecord(int userId, out string message)
        {
            bool result = dalSystem.deletePatientRecord(userId);

            if (result)
            {
                message = "Xóa hồ sơ khám thành công";
                return true;
            }
            else
            {
                message = "Xóa hồ sơ thất bại";
                return false;
            }
        }
    }
}
