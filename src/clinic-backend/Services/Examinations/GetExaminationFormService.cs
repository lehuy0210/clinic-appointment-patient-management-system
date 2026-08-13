using Dtos.Examinations;
using Repositories.Examinations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Services.Examinations
{
    public class GetExaminationFormService
    {
        private readonly GetExaminationFormRepository _repositoryGetExaminationForm;

        public GetExaminationFormService(GetExaminationFormRepository getExaminationFormRepository)
        {
            _repositoryGetExaminationForm = getExaminationFormRepository;
        }

        public async Task<DTO_ExaminationFormResponse?> GetExaminationForm(string formId, int userId, string roleId)
        {
            var data = await _repositoryGetExaminationForm.GetExaminationForm(formId, userId, roleId);

            return data;
        }
    }
}
