using Dtos;
using Service;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace API.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class AuthenticationController : ControllerBase
    {
        private readonly AuthenticationService _authService;

        public AuthenticationController(AuthenticationService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public IActionResult Register([FromBody] DTO_RegisterRequest request)
        {
            _authService.Register(request);

            var successResponse = new SuccessResponse
            {
                Success = new SuccessDetailInfo
                {
                    Code = "REGISTER_SUCCESS",
                    Message = "Đăng ký tài khoản thành công.",
                    Details = new List<SuccessDetail>
            {
                new SuccessDetail { Field = "username", Issue = request.Username }
            }
                }
            };

            return StatusCode(201, successResponse);
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] DTO_LoginRequest request)
        {
            DTO_LoginResponse userInfo = _authService.Login(request);

            var successResponse = new SuccessResponse
            {
                Success = new SuccessDetailInfo
                {
                    Code = "LOGIN_SUCCESS",
                    Message = "Đăng nhập thành công.",
                    Details = new List<SuccessDetail>
            {
                new SuccessDetail { Field = "id", Issue = userInfo.Id.ToString() },
                new SuccessDetail { Field = "username", Issue = userInfo.Username },
                new SuccessDetail { Field = "roleId", Issue = userInfo.RoleId }

            }
                }
            };

            return StatusCode(200, successResponse);
        }
        //[HttpPut("password")]
        //public IActionResult updatePassword([FromQuery] int id, [FromBody] JsonElement request)
        //{
        //    string newPassword = request.GetProperty("newPassword").GetString();


        //    bool result = bllSystem.updatePassword(id, newPassword, out string message);

        //    if(result)
        //    {
        //        return Ok(DTO_ApiResponse<object>.Ok(null, message));
        //    }
        //    else
        //    {
        //        return BadRequest(DTO_ApiResponse<object>.Fail(message));
        //    }
        //}

        //[HttpDelete]
        //public IActionResult deleteAccount([FromQuery] int id, [FromQuery] bool isActive)
        //{
        //    bool result = bllSystem.deleteAccount(id, isActive, out string message);

        //    if (result)
        //    {
        //        return Ok(DTO_ApiResponse<object>.Ok(null, message));
        //    }
        //    else
        //    {
        //        return BadRequest(DTO_ApiResponse<object>.Fail(message));
        //    }
        //}

        //[HttpPut("status")]
        //public IActionResult restoreAccount([FromQuery] int id, [FromQuery] bool isActive)
        //{
        //    bool result = bllSystem.restoreAccount(id, isActive, out string message);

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
