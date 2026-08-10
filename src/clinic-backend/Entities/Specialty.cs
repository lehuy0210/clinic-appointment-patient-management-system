using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class Specialty
    {
        [Key]
        [MaxLength(10)]
        public string? SpecialtyId { get; set; }

        [Required, MaxLength(100)]
        public string? SpecialtyName { get; set; }

        public ICollection<Doctor>? Doctor { get; set; }
    }
}
