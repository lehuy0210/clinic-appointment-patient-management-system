using BLL;
using DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Text.Json;

namespace API.Controllers
{
    [Route("staff")]
    [ApiController]
    public class ManageAccountController : ControllerBase
    {
        BLL_ManageAccount bllSystem = new BLL_ManageAccount();

        [HttpPost("account")]
        public IActionResult insertAccount([FromBody] JsonElement request)
        {
            string roleId = request.GetProperty("roleId").GetString();
            DTO_User account = null;

            var option = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            if (roleId == "VT-01")
            {
                account = JsonSerializer.Deserialize<DTO_Admin>(request.GetRawText(), option);
            }
            else if (roleId == "VT-02")
            {
                account = JsonSerializer.Deserialize<DTO_Doctor>(request.GetRawText(), option);
            }
            else if(roleId == "VT-03")
            {
                account = JsonSerializer.Deserialize<DTO_Receptionist>(request.GetRawText(), option);
            }

            bool result = bllSystem.insertAccount(account, out string message);

            if(result)
            {
                return Ok(DTO_ApiResponse<bool>.Ok(true, message));
            }
            else
            {
                return BadRequest(DTO_ApiResponse<bool>.Ok(false, message));
            }

        }
    }
}
