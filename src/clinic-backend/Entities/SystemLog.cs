using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities
{
    public class SystemLog
    {
        [Key]
        [MaxLength(10)]
        public string? LogId { get; set; }

        public int? Id { get; set; }

        [MaxLength(1000)]
        public string? Content { get; set; }

        public DateTime? Timestamp { get; set; }

        [ForeignKey("Id")]
        public User? User { get; set; }
    }
}
