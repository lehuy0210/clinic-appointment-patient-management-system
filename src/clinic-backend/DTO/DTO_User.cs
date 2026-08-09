using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace DTO
{
    public class DTO_User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string RoleId { get; set; }
        public bool isActive { get; set; }

        [JsonIgnore]
        public DTO_Role? Role { get; set; }
    }

    public class DTO_Doctor : DTO_User
    {
        public string DoctorId { get; set; }
        public string DoctorName { get; set; }
        public string? SpecialtyId { get; set; }

        [JsonIgnore]
        public DTO_Specialty? Specialty { get; set; }
    }

    public class DTO_Receptionist : DTO_User
    {
        public string ReceptionistId { get; set; }
        public string ReceptionistName { get; set; }
    }

    public class DTO_Admin : DTO_User
    {
        public string AdminId { get; set; }
        public string AdminName { get; set; }
    }

    public class DTO_Patient : DTO_User
    {
        public string PatientId { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public string? MedicalHistory { get; set; }
        public string Gender { get; set; }
        public string Address { get; set; }
        public string Email { get; set; }
        public string? Allergies { get; set; }
        public DateOnly DateOfBirth { get; set; }
    }
}
