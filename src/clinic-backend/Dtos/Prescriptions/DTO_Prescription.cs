using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dtos.Prescriptions
{
    public class DTO_CreatePrescriptionRequest
    {
        public string FormId { get; set; } = string.Empty;
        public List<DTO_PrescriptionDetailRequest> Medicines { get; set; } = new List<DTO_PrescriptionDetailRequest>();
    }

    public class DTO_PrescriptionDetailRequest
    {
        public string MedicineId { get; set; } = string.Empty;
        public string Dosage { get; set; } = string.Empty;
        public int PrescribedQuantity { get; set; }
    }
}
