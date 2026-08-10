using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dtos
{
    public class DTO_WorkScheduleRequest
    {
        public string DoctorId { get; set; } = string.Empty;
        public DateOnly Date { get; set; }
        public string? DayOff { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public int MaxSlots { get; set; }

    }
}
