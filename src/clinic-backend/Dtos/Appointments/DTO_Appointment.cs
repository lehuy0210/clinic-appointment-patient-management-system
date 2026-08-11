using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dtos.Appointments
{
    public class DTO_AppointmentRequest
    {
        public string TimeSlotId { get; set; } = string.Empty;
        public string? MedicalHistory { get; set; }
        public string? FullName { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public string? Gender { get; set; }
        public DateOnly? DateOfBirth { get; set; }

        public string? Address { get; set; }
    }
}
