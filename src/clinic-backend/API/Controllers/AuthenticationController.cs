using Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services;
using System.Security.Claims;
using System.Text.Json;

namespace API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/v1/users")]
    public class AuthenticationController : ControllerBase
    {
        private readonly AuthenticationService _authService;

        public AuthenticationController(AuthenticationService authService)
        {
            _authService = authService;
        }

        [AllowAnonymous]
        [HttpPost("register")]
        // FR-02: Đăng ký tài khoản.
        // UC: TestCaseRegister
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

        [AllowAnonymous]
        [HttpPost("login")]
        // FR-01: Đăng nhập.
        // UC: TestCaseLogin
        public IActionResult Login([FromBody] DTO_LoginRequest request)
        {
            DTO_LoginResponse userInfo = _authService.Login(request);

            string accessToken = _authService.GenerateJwtToken(userInfo);

            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None,
                Expires = DateTime.UtcNow.AddMinutes(30)
            };

            Response.Cookies.Append("access_token", accessToken, cookieOptions);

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
                },
                DataReponse = accessToken
            };

            return StatusCode(200, successResponse);
        }

        [Authorize(Roles = "VT-01")]
        [HttpPatch("password")]
        // FR-03: Cập nhật mật khẩu.
        // UC: TestCaseManagementAccount
        public IActionResult UpdatePassword([FromBody] DTO_UpdatePasswordRequest request)
        {
            _authService.UpdatePassword(request.Id, request, out string username);

            var successResponse = new SuccessResponse
            {
                Success = new SuccessDetailInfo
                {
                    Code = "UPDATE_PASSWORD_SUCCESS",
                    Message = "Cập nhật mật khẩu thành công.",
                    Details = new List<SuccessDetail>
            {
                new SuccessDetail { Field = "id", Issue = request.Id.ToString() },
                new SuccessDetail { Field = "username", Issue = username }
            }
                }
            };

            return StatusCode(200, successResponse);
        }

        [Authorize(Roles = "VT-01")]
        [HttpDelete]
        // FR-04: Xóa tài khoản.
        // UC: TestCaseManagementAccount
        public IActionResult DeleteAccount([FromBody] DTO_DeleteAccountRequest request)
        {
            _authService.DeleteAccount(request.Id, false);

            return StatusCode(204);
        }

        [HttpPost("logout")]
        public IActionResult Logout()
        {
            Response.Cookies.Delete("access_token", new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None
            });
            var successResponse = new SuccessResponse
            {
                Success = new SuccessDetailInfo
                {
                    Code = "LOGOUT_SUCCESS",
                    Message = "Đăng xuất thành công"
                }
            };

            return StatusCode(200, successResponse);
        }
    }
}
