using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dtos.Dashboard
{
    public class DTO_DashboardFilter
    {
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public string? DoctorId { get; set; }
        public string? SpecialtyId { get; set; }
    }

    public class DTO_ChartItem
    {
        public string ExamDate { get; set; } = string.Empty;
        public int ExamCount { get; set; }
    }

    public class DTO_FilterOption
    {
        public string Id { get; set; } = string.Empty; 
        public string Name { get; set; } = string.Empty;
    }

    public class DTO_DashboardResponse
    {
        public int TotalExams { get; set; }
        public double NoShowRate { get; set; }
        public double ReturnRate { get; set; }
        public List<DTO_ChartItem> ChartData { get; set; } = new List<DTO_ChartItem>();
        public List<DTO_FilterOption> Doctors { get; set; } = new List<DTO_FilterOption>();
        public List<DTO_FilterOption> Specialties { get; set; } = new List<DTO_FilterOption>();
    }
}
