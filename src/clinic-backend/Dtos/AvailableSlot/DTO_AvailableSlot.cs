using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dtos.AvailableSlot
{
    public class DTO_DoctorScheduleResponse
    {
        public List<string> AvailableDates { get; set; } = new List<string>();

        public List<DTO_AvailableSlotResponse> Slots { get; set; } = new List<DTO_AvailableSlotResponse>();
    }

    public class DTO_AvailableSlotResponse
    {
        public string TimeSlotId { get; set; } = string.Empty;
        public string Date { get; set; } = string.Empty;
        public string StartTime { get; set; } = string.Empty;
        public string EndTime { get; set; } = string.Empty;
        public int RemainingSlots { get; set; }
    }


}
