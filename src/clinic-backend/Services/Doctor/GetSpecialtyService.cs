using Dtos.Doctor;
using Repositories.Doctor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Doctor
{
    public class GetSpecialtyService
    {
        private readonly GetSpecialtyRepository _getSpecialtyRepository;

        public GetSpecialtyService(GetSpecialtyRepository getSpecialtyRepository)
        {
            _getSpecialtyRepository = getSpecialtyRepository;
        }

        // FR-05: Xem danh sách chuyên khoa.
        // UC: TestCaseWorkSchedule
        public async Task<List<DTO_SpecialtyResponse>> GetSpecialtyList()
        {
            return await _getSpecialtyRepository.GetSpecialtyList();
        }

    }
}
