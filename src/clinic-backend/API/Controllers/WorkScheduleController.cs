using BLL;
using DTO;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace API.Controllers
{
    [Route("schedule")]
    [ApiController]
    public class WorkScheduleController : ControllerBase
    {
        BLL_WorkSchedule bllSystem = new BLL_WorkSchedule();
        [HttpPut("register-specialty")]
        public IActionResult RegisterSpecialty([FromQuery] int id, [FromBody] JsonElement request)
        {
            string specialtyId = request.GetProperty("specialtyId").GetString();

            bool result = bllSystem.registerSpecialty(id, specialtyId, out string message);

            if (result)
            {
                return Ok(DTO_ApiResponse<bool>.Ok(true, message));
            }
            else
            {
                return BadRequest(DTO_ApiResponse<bool>.Fail(message));
            }
        }

    }
}
