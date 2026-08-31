using Dtos.AvailableSlot;
using Repositories.AvailableSlot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.AvailableSlot
{
    public class AvailableSlotService
    {
        private readonly AvailableSlotRepository _availableSlotRepository;

        public AvailableSlotService(AvailableSlotRepository availableSlotRepository)
        {
            _availableSlotRepository = availableSlotRepository;
        }

        // FR-10: Xem khung giờ còn trống để đặt lịch.
        // UC: TestCaseBookingAppointment
        public virtual async Task<DTO_DoctorScheduleResponse> GetAvailableSchedule(string doctorId, int userId, string roleId)
        {
            return await _availableSlotRepository.GetAvailableSchedule(doctorId, userId, roleId);
        }
    }
}
