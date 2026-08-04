using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class ExaminationForm
    {
        [Key]
        [MaxLength(10)]
        public string? FormId { get; set; }

        [MaxLength(10)]
        public string? AppointmentId { get; set; }

        [Required, MaxLength(100)]
        public string? Diagnosis { get; set; }

        [MaxLength(100)]
        public string? LabTestRequest { get; set; }

        [MaxLength(100)]
        public string? LabTestResult { get; set; }

        [ForeignKey("AppointmentId")]
        public Appointment? Appointment { get; set; }

        public ICollection<Prescription>? Prescription { get; set; }
    }
}
