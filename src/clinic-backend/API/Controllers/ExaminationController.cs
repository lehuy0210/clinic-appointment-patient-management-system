using Dtos;
using Dtos.Examinations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Examinations;
using System.Security.Claims;

namespace Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/v1/[controller]")]
    public class ExaminationController : ControllerBase
    {
        private readonly CreateExaminationFormService _createExaminationFormService;
        public ExaminationController(CreateExaminationFormService createExaminationFormService)
        {
            _createExaminationFormService = createExaminationFormService;
        }

        [Authorize(Roles = "VT-02")]
        [HttpPost]
        public async Task<IActionResult> CreateExaminationForm([FromBody] DTO_CreateExaminationFormRequest request)
        {
            var userIdClaim = User.FindFirst("id")?.Value ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            int currentUserId = 0;

            if (!string.IsNullOrEmpty(userIdClaim) && int.TryParse(userIdClaim, out int parsedId))
            {
                currentUserId = parsedId;
            }

            var formId = await _createExaminationFormService.CreateExaminationForm(request, currentUserId);

            var successResponse = new SuccessResponse
            {
                Success = new SuccessDetailInfo
                {
                    Code = "CREATE_EXAM_FORM_SUCCESS",
                    Message = "Ghi phiếu khám thành công.",
                    Details = new List<SuccessDetail>
                {
                    new SuccessDetail { Field = "formId", Issue = formId },
                    new SuccessDetail { Field = "appointmentId", Issue = request.AppointmentId }
                }
                }
            };

            return StatusCode(201, successResponse);
        }
    }
}
