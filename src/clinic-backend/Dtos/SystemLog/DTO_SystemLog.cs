using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dtos.SystemLog
{
    public class DTO_SystemLogResponse
    {
        public string LogId { get; set; } = string.Empty;

        public string UserName { get; set; } = string.Empty;

        public string Content { get; set; } = string.Empty;
        public DateTime? Timestamp { get; set; }
    }
}
