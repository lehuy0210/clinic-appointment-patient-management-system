using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Entities
{
    [Index(nameof(Email), IsUnique = true)]
    [Index(nameof(PhoneNumber), IsUnique = true)]
    public class Patient
    {
        [Key]
        [MaxLength(10)]
        public string? PatientId { get; set; }

        public int? Id { get; set; }

        [Required, MaxLength(50)]
        public string? FullName { get; set; }

        [Required, MaxLength(100),EmailAddress]
        public string? Email { get; set; }

        [Required, MaxLength(15)]
        public string? PhoneNumber { get; set; }

        [MaxLength(100)]
        public string? MedicalHistory { get; set; }

        [Required, MaxLength(5)]
        public string? Gender { get; set; }

        [Required, MaxLength(100)]
        public string? Address { get; set; }

        public DateOnly DateOfBirth { get; set; }

        [MaxLength(100)]
        public string? Allergies { get; set; }

        [ForeignKey("Id")]
        public User? User { get; set; }

        public ICollection<PatientRecord>? PatientRecord { get; set; }
        public ICollection<Appointment>? Appointment { get; set; }
    }
}
