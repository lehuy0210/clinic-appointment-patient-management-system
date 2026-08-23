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

    public class DTO_ExaminationFormResponse
    {
        public string FormId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty; 
        public string DoctorName { get; set; } = string.Empty; 
        public string Diagnosis { get; set; } = string.Empty;
        public string? LabTestRequest { get; set; }
        public string? LabTestResult { get; set; }
        public List<DTO_PrescriptionDetailResponse> Medicines { get; set; } = new List<DTO_PrescriptionDetailResponse>();
    }

    public class DTO_PrescriptionDetailResponse
    {
        public string MedicineName { get; set; } = string.Empty;
        public string Dosage { get; set; } = string.Empty;
        public int PrescribedQuantity { get; set; }
    }

    public class DTO_ExaminationFormListItemResponse
    {
        public string FormId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string DoctorName { get; set; } = string.Empty;
        public DateTime? ExaminationDate { get; set; }
        public string Status { get; set; } = string.Empty;
    }

    public class DTO_MedicineDetail
    {
        public string MedicineName { get; set; } = string.Empty;
        public string Dosage { get; set; } = string.Empty;
        public int PrescribedQuantity { get; set; }
    }

    public class DTO_HistoryExaminationFormList
    {
        public string FormId { get; set; } = string.Empty;
        public string AppointmentId { get; set; } = string.Empty;

        public string ExaminationDate { get; set; } = string.Empty;

        public string Diagnosis { get; set; } = string.Empty;
        public string LabTestRequest { get; set; } = string.Empty;
        public string LabTestResult { get; set; } = string.Empty;

        public List<DTO_MedicineDetail> Medicines { get; set; } = new List<DTO_MedicineDetail>();
    }
}
