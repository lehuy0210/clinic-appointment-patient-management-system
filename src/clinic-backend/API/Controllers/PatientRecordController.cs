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
        public async Task<IActionResult> SavePatientInfo(int? Id, [FromBody] DTO_SavePatientInfoRequest request)
        {
            var userIdClaim = User.FindFirst("id")?.Value ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            int currentUserId = Convert.ToInt32(userIdClaim);

            int targetPatientId;

            if(User.IsInRole("VT-04"))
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
        [HttpPost]
        public async Task<IActionResult> CreatePatientRecord([FromBody] DTO_CreatePatientRecordRequest request)
        {
            int? Id = await _patientRecordService.CreatePatientRecord(request);

            var successResponse = new SuccessResponse
            {
                Success = new SuccessDetailInfo
                {
                    Code = "CREATE_RECORD_SUCCESS",
                    Message = "Tạo hồ sơ khám thành công",
                    Details = new List<SuccessDetail>
                {
                    new SuccessDetail { Field = "Id", Issue = Id.ToString() }
                }
                }
            };

            return StatusCode(201, successResponse);
        }

        [Authorize(Roles = "VT-03, VT-04")]
        [HttpGet("{Id?}")]
        public async Task<IActionResult> GetPatientRecord(int? Id)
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

        [Authorize(Roles = "VT-03")]
        [HttpDelete]
        public IActionResult DeletePatientRecord([FromBody] DTO_DeletePatientRecordRequest request)
        {
            _patientRecordService.DeletePatientRecord(request.Id);

            return StatusCode(204);
        }


    }
}
