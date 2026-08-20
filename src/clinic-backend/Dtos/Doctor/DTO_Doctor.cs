using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dtos.Doctor
{
    public class DTO_DoctorResponse
    {
        public string DoctorId { get; set; } = string.Empty;
        public string DoctorName { get; set; } = string.Empty;
    }

    public class DTO_SpecialtyResponse
    {
        public string SpecialtyId { get; set; } = string.Empty;
        public string SpecialtyName { get; set; } = string.Empty;
    }

    public class DTO_MonthlyScheduleResponse
    {
        public List<string> WorkDates { get; set; } = new List<string>();
        public List<string> DayOffs { get; set; } = new List<string>();
    }
}
