using Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Services;
using System.Security.Claims;

namespace API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/v1/patients")]
    public class PatientRecordController : ControllerBase
    {
        private readonly PatientRecordService _patientRecordService;

        public PatientRecordController(PatientRecordService patientRecordService)
        {
            _patientRecordService = patientRecordService;
        }

        [Authorize(Roles = "VT-03, VT-04")]
        [HttpPut("{Id?}")]
        // FR-07: Cập nhật thông tin hồ sơ.
        // UC: TestCasePatientRecord
        public async Task<IActionResult> SavePatientInfo(int? Id, [FromBody] DTO_SavePatientInfoRequest request)
        {
            var userIdClaim = User.FindFirst("id")?.Value ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdClaim, out int currentUserId))
            {
                throw new ArgumentException("UNAUTHORIZED: Session không hợp lệ hoặc đã hết hạn.");
            }

            int targetPatientId;

            if (User.IsInRole("VT-04"))
            {
                // BR-08: Bệnh nhân chỉ được cập nhật hồ sơ của chính mình.
                targetPatientId = currentUserId;
            }
            else
            {
                if (!Id.HasValue)
                {
                    throw new ArgumentException("ID bệnh nhân không được để trống.");
                }
                targetPatientId = Id.Value;
            }


            if (ModelState.IsValid == false)
            {
                var errorMessage = ModelState.Values
                                     .SelectMany(v => v.Errors)
                                     .Select(e => e.ErrorMessage)
                                     .FirstOrDefault();

                throw new ArgumentException(errorMessage);
            }

            await _patientRecordService.SavePatientInfo(targetPatientId, request);

            var successResponse = new SuccessResponse
            {
                Success = new SuccessDetailInfo
                {
                    Code = "SAVE_PROFILE_SUCCESS",
                    Message = "Lưu thông tin thành công",
                    Details = new List<SuccessDetail>
            {
                new SuccessDetail { Field = "Id", Issue = targetPatientId.ToString() }
            }
                }
            };

            return StatusCode(201, successResponse);
        }

        [Authorize(Roles = "VT-03, VT-04")]
        [HttpPost("{Id?}")]
        // FR-08: Tạo hồ sơ khám.
        // UC: TestCasePatientRecord
        public async Task<IActionResult> CreatePatientRecord(int? Id, [FromBody] DTO_CreatePatientRecordRequest request)
        {
            var userIdClaim = User.FindFirst("id")?.Value ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            int currentUserId = Convert.ToInt32(userIdClaim);

            int targetPatientId;

            if (User.IsInRole("VT-04"))
            {
                targetPatientId = currentUserId;
            }
            else
            {
                if (!Id.HasValue)
                {
                    throw new ArgumentException("ID bệnh nhân không được để trống.");
                }
                targetPatientId = Id.Value;
            }

            request.Id = targetPatientId;

            int? recordId = await _patientRecordService.CreatePatientRecord(request);

            var successResponse = new SuccessResponse
            {
                Success = new SuccessDetailInfo
                {
                    Code = "CREATE_RECORD_SUCCESS",
                    Message = "Tạo hồ sơ khám thành công",
                    Details = new List<SuccessDetail>
                {
                    new SuccessDetail { Field = "Id", Issue = recordId.ToString() }
                }
                }
            };

            return StatusCode(201, successResponse);
        }

        [Authorize(Roles = "VT-03, VT-04")]
        [HttpGet("{id?}")]
        // FR-09: Xem hồ sơ khám.
        // UC: TestCaseGetPatientRecord
        public async Task<IActionResult> GetPatientRecord(int? id)
        {
            var userIdClaim = User.FindFirst("id")?.Value ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            int currentUserId = Convert.ToInt32(userIdClaim);

            int targetPatientId;

            if (User.IsInRole("VT-04"))
            {
                if (id.HasValue && id.Value != currentUserId)
                {
                    // BR-08: Bệnh nhân không được xem hồ sơ của người khác.
                    throw new ArgumentException("FORBIDDEN: Bạn không có quyền xem hồ sơ bệnh án của người khác!");
                }

                targetPatientId = currentUserId;
            }
            else
            {
                if (!id.HasValue)
                {
                    throw new ArgumentException("ID bệnh nhân không được để trống.");
                }
                targetPatientId = id.Value;
            }

            var response = await _patientRecordService.GetPatientRecord(targetPatientId);

            var successResponse = new SuccessResponse
            {
                Success = new SuccessDetailInfo
                {
                    Code = "GET_RECORD_SUCCESS",
                    Message = "Lấy thông tin thành công",
                    Details = new List<SuccessDetail>
                    {
                        new SuccessDetail
                        {
                            Field = "Id", Issue = targetPatientId.ToString()
                        }
                    }
                },
                DataReponse = response
            };
            return StatusCode(200, successResponse);
        }

        [Authorize(Roles = "VT-01")]
        [HttpDelete]
        // FR-08: Xóa hồ sơ khám.
        // UC: TestCasePatientRecord
        public async Task<IActionResult> DeletePatientRecord([FromBody] DTO_DeletePatientRecordRequest request)
        {
            await _patientRecordService.DeletePatientRecord(request.Id);

            return StatusCode(204);
        }


    }
}
