using Dtos;
using Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class WorkScheduleService
    {
        private readonly WorkScheduleRepository _workScheduleRepository;

        public WorkScheduleService(WorkScheduleRepository workScheduleRepository)
        {
            _workScheduleRepository = workScheduleRepository;
        }

        // FR-05: Khai báo chuyên khoa.
        // UC: TestCaseWorkSchedule
        public void RegisterSpecialty(int userId, string specialtyId)
        {
            _workScheduleRepository.RegisterSpecialty(userId, specialtyId);
        }

        // FR-06: Chuẩn hóa danh sách ngày nghỉ.
        // UC: TestCaseWorkSchedule
        public string? InsertDayOff(string? dayOff)
        {
            if (dayOff == null)
            {
                return null;
            }

            string? dayOffValid;
            string[] daySplit = dayOff.Split(',');
            List<string> listDayOff = new List<string>();

            foreach (string day in daySplit)
            {
                bool isExist = false;
                foreach (string dayoff in listDayOff)
                {
                    if (dayoff == day.Trim())
                    {
                        isExist = true;
                        break;
                    }
                }
                if (isExist == false)
                {
                    listDayOff.Add(day.Trim());
                }
            }

            if (listDayOff.Count > 0)
            {
                dayOffValid = string.Join(",", listDayOff);

                return dayOffValid;
            }
            return null;
        }

        // FR-06: Quản lý lịch làm việc.
        // UC: TestCaseWorkSchedule
        public async Task RegisterSchedule(int? userId, DTO_WorkScheduleRequest request)
        {
            string? checkedDayOff = InsertDayOff(request.DayOff);

            if (checkedDayOff != null && request.Date.HasValue)
            {
                string requestDateStr = request.Date.Value.ToString("yyyy-MM-dd");
                string[] disabledDays = checkedDayOff.Split(',');
                bool isDayOff = false;

                foreach (string d in disabledDays)
                {
                    if (d.Trim() == requestDateStr)
                    {
                        isDayOff = true;
                        break;
                    }
                }

                if (isDayOff)
                {
                    throw new InvalidOperationException("DAYOFF_CONFLICT: Ngày đăng ký trùng với ngày nghỉ");
                }
            }

            await _workScheduleRepository.RegisterSchedule
            (
                userId,
                request.DoctorId ?? "",
                request.Date.GetValueOrDefault(),

                checkedDayOff ?? "",

                request.StartTime.GetValueOrDefault(),
                request.EndTime.GetValueOrDefault(),

                request.MaxSlots ?? 0
            );
        }


    }
}
