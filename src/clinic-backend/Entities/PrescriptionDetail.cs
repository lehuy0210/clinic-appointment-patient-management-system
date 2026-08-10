using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class PrescriptionDetail
    {
        [Key, Column(Order = 0)]
        [MaxLength(10)]
        public string? PrescriptionId { get; set; }

        [Key, Column(Order = 1)]
        [MaxLength(10)]
        public string? MedicineId { get; set; }

        [Required, MaxLength(100)]
        public string? Dosage { get; set; }

        public int PrescribedQuantity { get; set; }

        [ForeignKey("PrescriptionId")]
        public Prescription? Prescription { get; set; }

        [ForeignKey("MedicineId")]
        public Medicine? Medicine { get; set; }
    }
}
