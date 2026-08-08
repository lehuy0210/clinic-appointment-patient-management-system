using Dtos;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Services;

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

        [HttpPut("{Id}")]
        public async Task<IActionResult> SavePatientInfo(int Id, [FromBody] DTO_SavePatientInfoRequest request)
        {
            if(ModelState.IsValid == false)
            {
                var errorMessage = ModelState.Values
                                     .SelectMany(v => v.Errors)
                                     .Select(e => e.ErrorMessage)
                                     .FirstOrDefault();

                throw new ArgumentException(errorMessage);
            }
            
            await _patientRecordService.SavePatientInfo(Id, request);

            var successResponse = new SuccessResponse
            {
                Success = new SuccessDetailInfo
                {
                    Code = "SAVE_PROFILE_SUCCESS",
                    Message = "Lưu thông tin thành công",
                    Details = new List<SuccessDetail>
            {
                new SuccessDetail { Field = "Id", Issue = Id.ToString() }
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

        [HttpGet("{Id}")]
        public async Task<IActionResult> GetPatientRecord([FromRoute]int Id)
        {
            var response = await _patientRecordService.GetPatientRecord(Id);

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
                            Field = "Id", Issue = Id.ToString()
                        }
                    } 
                },
                DataReponse = response
            };
            return StatusCode(200, successResponse);
        }

        [HttpDelete("{Id}")]
        public IActionResult DeletePatientRecord([FromRoute] int Id)
        {
            _patientRecordService.DeletePatientRecord(Id);

            return StatusCode(204);
        }


    }
}
