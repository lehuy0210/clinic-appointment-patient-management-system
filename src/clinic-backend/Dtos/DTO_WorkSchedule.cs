using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dtos
{
    public class DTO_WorkScheduleRequest
    {
        public string? DoctorId { get; set; }
        public DateOnly Date { get; set; }
        public string? DayOff { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public int MaxSlots { get; set; }

    }
}
