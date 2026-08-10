using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dtos
{
    public class DTO_SavePatientInfoRequest
    {
        [Required(ErrorMessage = "Họ tên không được để trống.")]
        public string FullName { get; set; } = string.Empty;
        [Required(ErrorMessage = "Email không được để trống.")]
        [EmailAddress(ErrorMessage = "Email không đúng định dạng.")]
        public string Email { get; set; } = string.Empty;
        [Required(ErrorMessage = "Số điện thoại không được để trống.")]
        public string PhoneNumber { get; set; } = string.Empty;
        public string MedicalHistory { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public DateOnly DateOfBirth { get; set; }
        public string Allergies { get; set; } = string.Empty;
    }

    public class DTO_CreatePatientRecordRequest
    {
        public int Id { get; set; }
        public bool IsActive { get; set; }
    }

    public class PatientRecordEntity
    {
        public string RecordId { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public string PatientId { get; set; } = string.Empty;
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string MedicalHistory { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public DateOnly DateOfBirth { get; set; }
        public string Allergies { get; set; } = string.Empty;
    } 

    public class DTO_PatientRecordResponse
    {
        public string RecordId { get; set; } = string.Empty;
        public DateTimeOffset CreatedDate { get; set; } 
        public string PatientId { get; set; } = string.Empty;
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty; 
        public string PhoneNumber { get; set; } = string.Empty;
        public string MedicalHistory { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public DateOnly DateOfBirth { get; set; } 
        public string Allergies { get; set; } = string.Empty;
    }

    public class DTO_DeletePatientRecordRequest
    {
        public int Id { get; set; }
    }

}
