using Dtos;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Service;

namespace API.Controllers
{
    [ApiController]
    [Route("api/v1/patients")]
    public class PatientRecordController : ControllerBase
    {
        private readonly PatientRecordService _patientRecordService;

        public PatientRecordController(PatientRecordService patientRecordService)
        {
            _patientRecordService = patientRecordService;
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> SavePatientInfo([FromBody] DTO_SavePatientInfoRequest request)
        {
            await _patientRecordService.SavePatientInfo(request);

            var successResponse = new SuccessResponse
            {
                Success = new SuccessDetailInfo
                {
                    Code = "SAVE_PROFILE_SUCCESS",
                    Message = "Lưu thông tin thành công",
                    Details = new List<SuccessDetail>
            {
                new SuccessDetail { Field = "Id", Issue = request.Id.ToString() }
            }
                }
            };

            return StatusCode(201, successResponse);
        }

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

        //[HttpGet("user/{userId}")]
        //public IActionResult getPatientRecord(int userId)
        //{
        //    var data = bllSystem.getPatientRecord(userId);

        //    var responseData = data.Select(data => new
        //    {
        //        RecordId = data.RecordId,
        //        CreatedDate = data.CreatedDate,
        //        PatientInfo = data.PatientInfo
        //    }).ToList();

        //    return Ok(DTO_ApiResponse<object>.Ok(responseData));
        //}

        //[HttpDelete("delete")]
        //public IActionResult deletePatientRecord([FromQuery] int userId)
        //{
        //    bool result = bllSystem.deletePatientRecord(userId, out string message);

        //    if (result)
        //    {
        //        return Ok(DTO_ApiResponse<object>.Ok(null, message));
        //    }
        //    else
        //    {
        //        return BadRequest(DTO_ApiResponse<object>.Fail(message));
        //    }
        //}


    }
}
