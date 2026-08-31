using Dtos.Medicines;
using Repositories.Medicines;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Medicines
{
    public class GetMedicineListService
    {
        private readonly GetMedicineListRepository _getMedicineListRepository;

        public GetMedicineListService(GetMedicineListRepository getMedicineListRepository)
        {
            _getMedicineListRepository = getMedicineListRepository;
        }

        // FR-16: Xem danh mục thuốc.
        // UC: TestCaseCreatePrescription
        public async Task<List<DTO_MedicineResponse>> GetMedicineList()
        {
            return await _getMedicineListRepository.GetMedicineList();
        }
    }
}
