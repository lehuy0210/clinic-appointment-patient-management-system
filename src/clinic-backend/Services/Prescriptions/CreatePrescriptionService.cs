using Dtos.Prescriptions;
using Repositories.Prescriptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Prescriptions
{
    public class CreatePrescriptionService
    {
        private readonly CreatePrescriptionRepository _repositoryCreatePrescription;

        public CreatePrescriptionService(CreatePrescriptionRepository repositoryCreatePrescription)
        {
            _repositoryCreatePrescription = repositoryCreatePrescription;
        }
        // FR-16: Kê đơn thuốc.
        // UC: TestCaseCreatePrescription
        public async Task CreatePrescription(DTO_CreatePrescriptionRequest request, int userId)
        {
            await _repositoryCreatePrescription.CreatePrescription(request.FormId, userId, request.Medicines);
        }
    }
}
