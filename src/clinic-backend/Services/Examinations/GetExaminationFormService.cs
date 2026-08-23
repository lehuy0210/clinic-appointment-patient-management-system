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

        public virtual async Task<DTO_ExaminationFormResponse?> GetExaminationForm(string formId, int userId, string roleId)
        {
            var data = await _repositoryGetExaminationForm.GetExaminationForm(formId, userId, roleId);

            if(data == null)
            {
                throw new Exception("NOT_FOUND: Không tìm thấy phiếu khám.");
            }

            return data;
        }

        public async Task<List<DTO_ExaminationFormListItemResponse>> GetAllExaminationForms(int userId, string roleId)
        {
            var list = await _repositoryGetExaminationForm.GetAllExaminationForms(userId, roleId);

            if (list == null || list.Count == 0)
            {
                throw new Exception("NOT_FOUND: Danh sách phiếu khám rỗng");
            }

            return list;
        }

        public async Task<IEnumerable<DTO_HistoryExaminationFormList>> GetHistoryByAppointmentId(string appointmentId)
        {
            return await _repositoryGetExaminationForm.GetHistoryByAppointmentId(appointmentId);
        }
    }
}
