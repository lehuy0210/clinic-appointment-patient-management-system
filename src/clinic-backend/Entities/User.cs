using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string? Username { get; set; }

        [Required, MaxLength(100)]
        public string? Password { get; set; }

        [MaxLength(10)]
        public string? RoleId { get; set; }

        public bool IsActive { get; set; } = true;

        [ForeignKey("RoleId")]
        public Role? Role { get; set; }

        public Patient? Patient { get; set; }
        public Admin? Admin { get; set; }
        public Receptionist? Receptionist { get; set; }
        public Doctor? Doctor { get; set; }
        public ICollection<SystemLog>? SystemLog { get; set; }
    }
}
