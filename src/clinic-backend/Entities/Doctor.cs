using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    [Index(nameof(Email), IsUnique = true)]
    public class Doctor
    {
        [Key]
        [MaxLength(10)]
        public string? DoctorId { get; set; }

        [Required, MaxLength(100)]
        public string? DoctorName { get; set; }

        [Required, MaxLength(100), EmailAddress]
        public string? Email { get; set; }

        [MaxLength(500)]
        public string? DayOff { get; set; }

        [MaxLength(10)]
        public string? SpecialtyId { get; set; }

        public int? Id { get; set; }

        [ForeignKey("Id")]
        public User? User { get; set; }

        [ForeignKey("SpecialtyId")]
        public Specialty? Specialty { get; set; }

        public ICollection<TimeSlot>? TimeSlot { get; set; }
    }
}
