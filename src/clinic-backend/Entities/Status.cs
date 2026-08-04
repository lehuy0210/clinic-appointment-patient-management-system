using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class Status
    {
        [Key]
        [MaxLength(10)]
        public string? StatusId { get; set; }

        [MaxLength(100)]
        public string? StatusName { get; set; }

        public ICollection<Appointment>? Appointment { get; set; }
    }
}
