using Dtos.Appointments;
using Repositories.Appointments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Appointments
{
    public class GetPatientAppointmentService
    {
        private readonly GetPatientAppointmentRepository _repositoryGetPatientAppointment;

        public GetPatientAppointmentService(GetPatientAppointmentRepository repositoryGetPatientAppointment)
        {
            _repositoryGetPatientAppointment = repositoryGetPatientAppointment;
        }

        public async Task<List<DTO_GetPatientAppointmentResponse>> GetPatientAppointment(int userId)
        {
            return await _repositoryGetPatientAppointment.GetPatientAppointment(userId);
        }
    }
}
