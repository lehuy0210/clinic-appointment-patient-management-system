using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class Receptionist
    {
        [Key]
        [MaxLength(10)]
        public string? ReceptionistId { get; set; }

        [Required, MaxLength(100)]
        public string? ReceptionistName { get; set; }

        public int? Id { get; set; }

        [ForeignKey("Id")]
        public User? User { get; set; }
    }
}
