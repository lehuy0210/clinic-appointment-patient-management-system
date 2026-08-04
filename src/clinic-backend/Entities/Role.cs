using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class Role
    {
        [Key]
        [MaxLength(10)]
        public string? RoleId { get; set; }

        [MaxLength(100)]
        public string? RoleName { get; set; }

        public ICollection<User>? User { get; set; }
    }
}
