using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dtos.Examinations
{
    public class DTO_CreateExaminationFormRequest
    {
        public string AppointmentId { get; set; } = string.Empty;

        public string Diagnosis { get; set; } = string.Empty;
        public string? LabTestRequest { get; set; }
        public string? LabTestResult { get; set; }
    }
}
