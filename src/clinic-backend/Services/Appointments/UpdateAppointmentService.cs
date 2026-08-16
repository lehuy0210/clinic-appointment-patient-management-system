using Dtos.Appointments;
using Repositories.Appointments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Appointments
{
    public class UpdateAppointmentService
    {
        private readonly UpdateAppointmentRepository _updateAppointmentRepository;

        public UpdateAppointmentService(UpdateAppointmentRepository updateAppointmentRepository)
        {
            _updateAppointmentRepository = updateAppointmentRepository;
        }

        public async Task<string> UpdateAppointment(DTO_UpdateAppointmentRequest request, int currentUserId)
        {
            string newAppointmentId = await _updateAppointmentRepository.UpdateAppointment(
                request.OldAppointmentId,
                request.PatientId,
                request.NewTimeSlotId,
                currentUserId
            );

            return newAppointmentId;
        }
    }
}
