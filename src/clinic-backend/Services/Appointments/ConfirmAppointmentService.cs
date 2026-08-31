using Dtos.Appointments;
using Repositories.Appointments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Appointments
{
    public class ConfirmAppointmentService
    {
        private readonly ConfirmAppointmentRepository _repositoryConfirmAppointment;
        public ConfirmAppointmentService(ConfirmAppointmentRepository repositoryConfirmAppointment)
        {
            _repositoryConfirmAppointment = repositoryConfirmAppointment;
        }

        // FR-14: Xác nhận lịch hẹn.
        // UC: TestCaseConfirmAppointment
        public async Task ConfirmAppointment(DTO_ConfirmAppointmentRequest request, int currentUserId)
        {
            await _repositoryConfirmAppointment.ConfirmAppointment(
            request.AppointmentId,
            request.NewStatusId,
            currentUserId
            );
        }
    }
}
