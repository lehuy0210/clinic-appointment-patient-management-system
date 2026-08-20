using Dtos.Appointments;
using Entities;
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

        public virtual async Task<DTO_GetPatientAppointmentResponse> GetPatientAppointment(string appointmentId, int userId)
        {
            var appointment = await _repositoryGetPatientAppointment.GetPatientAppointment(appointmentId, userId);

            if (appointment == null)
            {
                throw new Exception("NOT_FOUND: Không tìm thấy lịch khám.");
            }

            return appointment;
        }

        public async Task<List<DTO_PatientAppointmentListItemResponse>> GetAllPatientAppointments(int userId)
        {
            var appointments = await _repositoryGetPatientAppointment.GetAllPatientAppointments(userId);

            if (appointments == null || appointments.Count == 0)
            {
                throw new Exception("NOT_FOUND: Danh sách lịch khám rỗng");
            }

            return appointments;
        }

        public async Task<List<DTO_PatientAppointmentManagementListItemResponse>> GetAllAppointments()
        {
            return await _repositoryGetPatientAppointment.GetAllAppointments();
        }
    }
}
