using Dtos;
using Dtos.Examinations;
using Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.SqlServer.Server;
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
        private readonly GetExaminationFormService _GetExaminationFormService;
        public ExaminationController(CreateExaminationFormService createExaminationFormService, GetExaminationFormService getExaminationFormService)
        {
            _createExaminationFormService = createExaminationFormService;
            _GetExaminationFormService = getExaminationFormService;
        }

        [Authorize(Roles = "VT-02")]
        [HttpPost]
        // FR-15: Ghi phiếu khám.
        // UC: TestCaseCreateExaminationForm
        public async Task<IActionResult> CreateExaminationForm([FromBody] DTO_CreateExaminationFormRequest request)
        {
            var userIdClaim = User.FindFirst("id")?.Value ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdClaim, out int currentUserId))
            {
                throw new ArgumentException("UNAUTHORIZED: Session không hợp lệ hoặc đã hết hạn.");
            }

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

        [Authorize(Roles = "VT-02,VT-04")]
        [HttpGet("{id}")]
        // FR-17: Xem phiếu khám.
        // UC: TestCaseGetExaminationForm
        public async Task<IActionResult> GetExaminationForm(string id)
        {
            var userIdClaim = User.FindFirst("id")?.Value ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdClaim, out int currentUserId))
            {
                throw new ArgumentException("UNAUTHORIZED: Session không hợp lệ hoặc đã hết hạn.");
            }

            string currentRoleId = "";

            if (User.IsInRole("VT-02"))
            {
                currentRoleId = "VT-02";
            }
            else if (User.IsInRole("VT-04"))
            {
                currentRoleId = "VT-04";
            }

            var formDetail = await _GetExaminationFormService.GetExaminationForm(id, currentUserId, currentRoleId);

            var successResponse = new SuccessResponse
            {
                Success = new SuccessDetailInfo
                {
                    Code = "GET_EXAMINATION_FORM_SUCCESS",
                    Message = "Lấy thông tin phiếu khám thành công.",
                    Details = new List<SuccessDetail>
                    {
                        new SuccessDetail { Field = "FormId", Issue = id}
                    }
                },
                DataReponse = formDetail
            };

            return StatusCode(200, successResponse);

        }

        [Authorize(Roles = "VT-02, VT-04")]
        [HttpGet]
        // FR-17: Xem phiếu khám.
        // UC: TestCaseGetExaminationForm
        public async Task<IActionResult> GetAllExaminationForms()
        {
            var userIdClaim = User.FindFirst("id")?.Value ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdClaim, out int currentUserId))
            {
                throw new ArgumentException("UNAUTHORIZED: Session không hợp lệ hoặc đã hết hạn.");
            }

            string currentRoleId = string.Empty;
            if (User.IsInRole("VT-02"))
            {
                currentRoleId = "VT-02";
            }
            else if (User.IsInRole("VT-04"))
            {
                currentRoleId = "VT-04";
            }

            var forms = await _GetExaminationFormService.GetAllExaminationForms(currentUserId, currentRoleId);

            var successResponse = new SuccessResponse
            {
                Success = new SuccessDetailInfo
                {
                    Code = "GET_ALL_EXAMINATION_FORMS_SUCCESS",
                    Message = "Lấy danh sách phiếu khám thành công.",
                    Details = new List<SuccessDetail>
            {
                new SuccessDetail { Field = "UserId", Issue = currentUserId.ToString() }
            }
                },
                DataReponse = forms
            };

            return StatusCode(200, successResponse);
        }

        [Authorize(Roles = "VT-02")]
        [HttpGet("{appointmentId}/history")]
        // FR-17: Xem lịch sử phiếu khám.
        // UC: TestCaseGetExaminationForm
        public async Task<IActionResult> GetHistoryByAppointmentId(string appointmentId)
        {
            var userIdClaim = User.FindFirst("id")?.Value ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdClaim, out int userId))
            {
                throw new ArgumentException("UNAUTHORIZED: Session không hợp lệ hoặc đã hết hạn.");
            }

            var historyData = await _GetExaminationFormService.GetHistoryByAppointmentId(appointmentId, userId);

            var successResponse = new SuccessResponse
            {
                Success = new SuccessDetailInfo
                {
                    Code = "GET_ALL_EXAMINATION_FORMS_SUCCESS",
                    Message = "Lấy danh sách phiếu khám thành công."
                },
                DataReponse = historyData
            };

            return StatusCode(200, successResponse);
        }
    }
}
