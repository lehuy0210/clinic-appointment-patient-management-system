using Dtos.Appointments;
using Repositories.Appointments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Appointments
{
    public class CancelAppointmentService
    {
        private readonly CancelAppointmentRepository _repositoryCancelAppointment;

        public CancelAppointmentService(CancelAppointmentRepository repositoryCancelAppointment)
        {
            _repositoryCancelAppointment = repositoryCancelAppointment;
        }

        // FR-12: Hủy lịch khám.
        // UC: TestCaseCancelAppointment
        public async Task CancelAppointment(DTO_CancelAppointmentRequest request, int currentUserId)
        {
            var appointment = await _repositoryCancelAppointment.GetAppointmentInfo(request.AppointmentId);

            if (appointment == null)
            {
                throw new ArgumentException("NOT_FOUND: Không tìm thấy thông tin lịch khám");
            }

            if (appointment.StatusId == DTO_AppointmentStatusId.Cancelled)
            {
                throw new InvalidOperationException("ALREADY_CANCELED: Đã hủy lịch rồi thì không được cập nhật gì cả.");
            }

            await _repositoryCancelAppointment.CancelAppointment(appointment.AppointmentId, appointment.TimeSlotId, currentUserId);
        }

    }
}
