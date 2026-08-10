using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class PatientRecord
    {
        [Key]
        [MaxLength(10)]
        public string? RecordId { get; set; }

        [MaxLength(10)]
        public string? PatientId { get; set; }

        public DateTime? CreatedDate { get; set; }
        public bool IsActive { get; set; } = true;

        [ForeignKey("PatientId")]
        public Patient? Patient { get; set; }
    }
}
