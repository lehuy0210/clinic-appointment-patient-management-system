using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class Appointment
    {
        [Key]
        [MaxLength(10)]
        public string? AppointmentId { get; set; }

        [MaxLength(10)]
        public string? TimeSlotId { get; set; }

        [MaxLength(10)]
        public string? PatientId { get; set; }

        [MaxLength(10)]
        public string? StatusId { get; set; }

        [ForeignKey("TimeSlotId")]
        public TimeSlot? TimeSlot { get; set; }

        [ForeignKey("PatientId")]
        public Patient? Patient { get; set; }

        [ForeignKey("StatusId")]
        public Status? Status { get; set; }
        public bool IsReminded { get; set; } = false;
        public bool IsConfirmEmailSent { get; set; } = false;
        public ICollection<ExaminationForm>? ExaminationForm { get; set; }
    }
}
