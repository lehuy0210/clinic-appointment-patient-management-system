using Dtos;
using Dtos.Prescriptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Prescriptions;
using System.Security.Claims;

namespace Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/v1/[controller]")]
    public class PrescriptionController : ControllerBase
    {
        private readonly CreatePrescriptionService _serviceCreatePrescription;

        public PrescriptionController(CreatePrescriptionService serviceCreatePrescription)
        {
            _serviceCreatePrescription = serviceCreatePrescription;
        }

        [Authorize(Roles = "VT-02")]
        [HttpPost]
        // FR-16: Kê đơn thuốc.
        // UC: TestCaseCreatePrescription
        public async Task<IActionResult> CreatePrescription([FromBody] DTO_CreatePrescriptionRequest request)
        {
            var userIdClaim = User.FindFirst("id")?.Value ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            int currentUserId = 0;

            if (!string.IsNullOrEmpty(userIdClaim) && int.TryParse(userIdClaim, out int parsedId))
            {
                currentUserId = parsedId;
            }

            await _serviceCreatePrescription.CreatePrescription(request, currentUserId);

            var successResponse = new SuccessResponse
            {
                Success = new SuccessDetailInfo
                {
                    Code = "CREATE_PRESCRIPTION_SUCCESS",
                    Message = "Kê đơn thuốc thành công.",
                    Details = new List<SuccessDetail>
                    {
                        new SuccessDetail { Field = "Id", Issue = currentUserId.ToString() },
                        new SuccessDetail { Field = "FormId", Issue = request.FormId }
                    }
                }
            };

            return StatusCode(201, successResponse);

        }
    }
}
