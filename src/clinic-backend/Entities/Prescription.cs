using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class Prescription
    {
        [Key]
        [MaxLength(10)]
        public string? PrescriptionId { get; set; }

        [MaxLength(10)]
        public string? FormId { get; set; }

        public DateTime? PrescribedDate { get; set; }

        [ForeignKey("FormId")]
        public ExaminationForm? ExaminationForm { get; set; }

        public ICollection<PrescriptionDetail>? PrescriptionDetail { get; set; }
    }
}
