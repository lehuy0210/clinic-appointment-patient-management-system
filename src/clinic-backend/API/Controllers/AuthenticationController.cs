using Dtos;
using Services;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace API.Controllers
{
    [ApiController]
    [Route("api/v1/users")]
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
        [HttpPatch("{id}/password")]
        public IActionResult UpdatePassword([FromRoute] int id, [FromBody] DTO_UpdatePasswordRequest request)
        {
            _authService.UpdatePassword(id, request, out string username);

            var successResponse = new SuccessResponse
            {
                Success = new SuccessDetailInfo
                {
                    Code = "UPDATE_PASSWORD_SUCCESS",
                    Message = "Cập nhật mật khẩu thành công.",
                    Details = new List<SuccessDetail>
            {
                new SuccessDetail { Field = "id", Issue = id.ToString() },
                new SuccessDetail { Field = "username", Issue = username }
            }
                }
            };

            return StatusCode(200, successResponse);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteAccount([FromRoute] int id)
        {
            _authService.DeleteAccount(id, false);

            return StatusCode(204);
        }
    }
}
