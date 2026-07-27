using BLL;
using DTO;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace API.Controllers
{
    [Route("auth")]
    [ApiController]
    public class AuthenticationController : ControllerBase
    {
        BLL_Authentication bllSystem = new BLL_Authentication();

        [HttpPost("register")]
        public IActionResult Register([FromBody] DTO_User user)
        {
            user.isActive = true;
            user.RoleId = "VT-01";

            bool result = bllSystem.Register(user, out string message);

            if (result)
                {
                    return Ok(DTO_ApiResponse<DTO_User>.Ok(user, message));
                }
                else
                {
                    return BadRequest(DTO_ApiResponse<DTO_User>.Fail(message));
                }
        }
        [HttpPost("login")]
        public IActionResult Login([FromBody] JsonElement request)
        {
            string username = request.GetProperty("userName").GetString();
            string password = request.GetProperty("passWord").GetString();

            var result = bllSystem.Login(username, password, out string message);

            if(result != null)
            {
                return Ok(DTO_ApiResponse<DTO_User>.Ok(result, message));
            }
            return BadRequest(DTO_ApiResponse<DTO_User>.Fail(message));
        }
        [HttpPut("password")]
        public IActionResult updatePassword([FromBody] JsonElement request)
        {
            int id = request.GetProperty("id").GetInt32();
            string newPassword = request.GetProperty("newPassword").GetString();

            bool result = bllSystem.updatePassword(id, newPassword, out string message);
            
            if(result)
            {
                return Ok(DTO_ApiResponse<object>.Ok(null, message));
            }
            else
            {
                return BadRequest(DTO_ApiResponse<object>.Fail(message));
            }
        }

        [HttpDelete("{id}")]
        public IActionResult deleteAccount(int id, [FromQuery] bool isActive)
        {
            bool ketQuaBLL = bllSystem.deleteAccount(id, isActive, out string message);

            if (ketQuaBLL)
            {
                return Ok(DTO_ApiResponse<object>.Ok(null, message));
            }
            else
            {
                return BadRequest(DTO_ApiResponse<object>.Fail(message));
            }
        }

        [HttpPut("{id}/status")]
        public IActionResult restoreAccount(int id, [FromQuery] bool isActive)
        {
            bool result = bllSystem.restoreAccount(id, isActive, out string message);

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
