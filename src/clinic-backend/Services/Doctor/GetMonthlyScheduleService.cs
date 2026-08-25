using Dtos.Doctor;
using Repositories.Doctor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Doctor
{
    public class GetMonthlyScheduleService
    {
        private readonly GetMonthlyScheduleRepository _getMonthlyScheduleRepository;

        public GetMonthlyScheduleService(GetMonthlyScheduleRepository monthlyScheduleRepository)
        {
            _getMonthlyScheduleRepository = monthlyScheduleRepository;
        }

        // FR-06: Xem lịch làm việc của bác sĩ.
        // UC: TestCaseWorkSchedule
        public async Task<DTO_MonthlyScheduleResponse> GetMyMonthSchedule(int userId, int month, int year)
        {
            var (dbWorkDates, dayOffString) = await _getMonthlyScheduleRepository.GetMonthlySchedule(userId, month, year);

            var response = new DTO_MonthlyScheduleResponse();

            response.WorkDates = dbWorkDates.Select(d => d.ToString("yyyy-MM-dd")).ToList();

            if (!string.IsNullOrEmpty(dayOffString))
            {
                var allDayOffs = dayOffString.Split(',', StringSplitOptions.RemoveEmptyEntries);
                foreach (var day in allDayOffs)
                {
                    if (DateTime.TryParse(day.Trim(), out DateTime parsedDate))
                    {
                        if (parsedDate.Month == month && parsedDate.Year == year)
                        {
                            response.DayOffs.Add(parsedDate.ToString("yyyy-MM-dd"));
                        }
                    }
                }
            }

            return response;
        }
    }
}
