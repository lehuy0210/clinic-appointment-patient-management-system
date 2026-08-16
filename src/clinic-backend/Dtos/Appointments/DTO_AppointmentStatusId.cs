using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dtos.Appointments
{
    public class DTO_AppointmentStatusId
    {
        public const string Pending = "S-01";  
        public const string Confirmed = "S-02";   
        public const string Examined = "S-03"; 
        public const string Completed = "S-04";  
        public const string Cancelled = "S-05";   
        public const string Missed = "S-06";      
    }
}
