using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class TimeSlot
    {
        [Key]
        [MaxLength(10)]
        public string? TimeSlotId { get; set; }

        [MaxLength(10)]
        public string? DoctorId { get; set; }

        public DateOnly Date { get; set; }

        public TimeOnly? StartTime { get; set; }
        public TimeOnly? EndTime { get; set; }
        public int? MaxSlots { get; set; }
        public int? BookedSlots { get; set; }

        [ForeignKey("DoctorId")]
        public Doctor? Doctor { get; set; }

        public ICollection<Appointment>? Appointments { get; set; }
    }
}
