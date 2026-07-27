using BLL;
using DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace API.Controllers
{
    [Route("profile")]
    [ApiController]
    public class PatientRecordController : ControllerBase
    {
        BLL_PatientRecord bllSystem = new BLL_PatientRecord();

        [HttpPut]
        public IActionResult savePatientInfo([FromBody] DTO_Patient profile)
        {
            bool result = bllSystem.savePatientInfo(profile, out string message);

            if(result)
            {
                return Ok(DTO_ApiResponse<DTO_Patient>.Ok(profile, message));
            }
            else
            {
                return BadRequest(DTO_ApiResponse<DTO_Patient>.Fail(message));
            }
        }
        [HttpPost("{id}")]
        public IActionResult createPatientRecord(string id)
        {
                bool result = bllSystem.createPatientRecord(id, out string message);

                if (result)
                {
                    return Ok(DTO_ApiResponse<object>.Ok(null, message));
                }
                else
                {
                    return BadRequest(DTO_ApiResponse<object>.Fail(message));
                }
        }
    }
}
