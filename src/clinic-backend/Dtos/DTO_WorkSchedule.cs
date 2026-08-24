using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dtos
{
    public class DTO_WorkScheduleRequest
    {
        public string? DoctorId { get; set; }
        public DateOnly? Date { get; set; }
        public string? DayOff { get; set;
        }
        public TimeOnly? StartTime { get; set; }
        public TimeOnly? EndTime { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Số lượng nhận khám không được âm.")]
        public int? MaxSlots { get; set; }

    }
}
