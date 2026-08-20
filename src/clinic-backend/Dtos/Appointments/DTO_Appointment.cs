using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dtos.Appointments
{
    public class DTO_AppointmentRequest
    {
        public string TimeSlotId { get; set; } = string.Empty;
        public string? MedicalHistory { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Vui lòng nhập họ và tên.")]
        public string? FullName { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Vui lòng nhập số điện thoại.")]
        [RegularExpression(@"^[0-9]{10,15}$", ErrorMessage = "Số điện thoại không hợp lệ.")]
        public string? PhoneNumber { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Vui lòng nhập email.")]
        [EmailAddress(ErrorMessage = "Định dạng email không hợp lệ.")]
        public string? Email { get; set; }

        public string? Gender { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn ngày sinh.")]
        public DateOnly? DateOfBirth { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "Vui lòng nhập địa chỉ.")]
        public string? Address { get; set; }
    }

    public class DTO_CancelAppointmentRequest
    {
        public required string AppointmentId { get; set; }
        public string? Content { get; set; }
    }

    public class DTO_AppointmentInfo
    {
        public string AppointmentId { get; set; } = string.Empty;
        public string PatientId { get; set; } = string.Empty;
        public string StatusId { get; set; } = string.Empty;
        public string TimeSlotId { get; set; } = string.Empty;
    }
    public class DTO_UpdateAppointmentRequest
    {
        public string OldAppointmentId { get; set; } = string.Empty;
        public string PatientId { get; set; } = string.Empty;
        public string NewTimeSlotId { get; set; } = string.Empty;
    }

    public class DTO_ConfirmAppointmentRequest
    {
        public string AppointmentId { get; set; } = string.Empty;
        public string NewStatusId { get; set; } = string.Empty;
    }

    public class DTO_GetPatientAppointmentResponse
    {
        public string AppointmentId { get; set; } = string.Empty;
        public string DoctorName { get; set; } = string.Empty;
        public DateTime AppointmentDate { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public string StatusName { get; set; } = string.Empty;
    }

    public class DTO_PatientAppointmentListItemResponse
    {
        public string AppointmentId { get; set; } = string.Empty;
        public string DoctorName { get; set; } = string.Empty;
        public DateTime AppointmentDate { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public string StatusName { get; set; } = string.Empty;
    }

    public class DTO_PatientAppointmentManagementListItemResponse
    {
        public string AppointmentId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string DoctorName { get; set; } = string.Empty;
        public DateTime AppointmentDate { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public string StatusName { get; set; } = string.Empty;
    }
}
