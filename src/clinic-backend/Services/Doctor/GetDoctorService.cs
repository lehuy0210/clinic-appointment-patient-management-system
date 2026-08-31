using Dtos.Doctor;
using Repositories.Doctor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Doctor
{
    public class GetDoctorService
    {
        private readonly GetDoctorRepository _getDoctorRepository;

        public GetDoctorService(GetDoctorRepository getDoctorRepository)
        {
            _getDoctorRepository = getDoctorRepository;
        }

        // FR-05: Xem bác sĩ theo chuyên khoa.
        // UC: TestCaseWorkSchedule
        public async Task<List<DTO_DoctorResponse>> GetDoctorsBySpecialtyId(string specialtyId)
        {
            return await _getDoctorRepository.GetDoctorsBySpecialtyId(specialtyId);
        }
    }
}
