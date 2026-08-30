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
    public class Receptionist
    {
        [Key]
        [MaxLength(10)]
        public string? ReceptionistId { get; set; }

        [Required, MaxLength(100)]
        public string? ReceptionistName { get; set; }
        [Required, MaxLength(100), EmailAddress]
        public string? Email { get; set; }

        public int? Id { get; set; }

        [ForeignKey("Id")]
        public User? User { get; set; }
    }
}
