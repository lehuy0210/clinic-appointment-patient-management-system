using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class Medicine
    {
        [Key]
        [MaxLength(10)]
        public string? MedicineId { get; set; }

        [MaxLength(100)]
        public string? MedicineName { get; set; }

        [Required]
        public int StockQuantity { get; set; }

        public ICollection<PrescriptionDetail>? PrescriptionDetail { get; set; }
    }
}
