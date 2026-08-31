using Dtos.Examinations;
using Repositories.Examinations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Examinations
{
    public class CreateExaminationFormService
    {
        private readonly CreateExaminationFormRepository _createExaminationFormRepository;

        public CreateExaminationFormService(CreateExaminationFormRepository createExaminationFormRepository)
        {
            _createExaminationFormRepository = createExaminationFormRepository;
        }

        // FR-15: Ghi phiếu khám.
        // UC: TestCaseCreateExaminationForm
        public async Task<string> CreateExaminationForm(DTO_CreateExaminationFormRequest request, int currentUserId)
        {
            return await _createExaminationFormRepository.CreateExaminationForm(
                request.AppointmentId,
                request.Diagnosis,
                request.LabTestRequest,
                request.LabTestResult,
                currentUserId
            );
        }
    }
}
