using Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Services;
using System.Text.Json;

namespace API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/v1/accounts")]
    public class ManageAccountController : ControllerBase
    {
        private readonly AccountManagementService _accountManagementService;

        public ManageAccountController(AccountManagementService accountManagementService)
        {
            _accountManagementService = accountManagementService;
        }

        [Authorize(Roles = "VT-01")]
        [HttpPost]
        // FR-04: Quản lý tài khoản.
        // UC: TestCaseManagementAccount
        public IActionResult InsertAccount([FromBody] DTO_InsertAccountRequest request)
        {
            DTO_InsertAccountReponse createdAccountRequest = _accountManagementService.InsertAccount(request, request.Role);

            var successResponse = new SuccessResponse
            {
                Success = new SuccessDetailInfo
                {
                    Code = "INSERT_ACCOUNT_SUCCESS",
                    Message = "Thêm tài khoản thành công.",
                    Details = new List<SuccessDetail>
            {
                new SuccessDetail { Field = "Id", Issue = createdAccountRequest.Id.ToString() },
                new SuccessDetail { Field = "username", Issue = createdAccountRequest.Username },
                new SuccessDetail { Field = "roleId", Issue = createdAccountRequest.RoleId }
            }
                }
            };

            return StatusCode(201, successResponse);
        }

        [Authorize(Roles = "VT-01")]
        [HttpGet]
        // FR-04: Xem danh sách tài khoản đang hoạt động.
        // UC: TestCaseManagementAccount
        public async Task<IActionResult> GetUsersIsActiveList()
        {
            var users = await _accountManagementService.GetUsersIsActiveListAsync();

            var successResponse = new SuccessResponse
            {
                Success = new SuccessDetailInfo
                {
                    Code = "GET_ACTIVE_USERS_SUCCESS",
                    Message = "Lấy danh sách tài khoản đang hoạt động thành công.",
                    Details = new List<SuccessDetail>()
                },
                DataReponse = users
            };

            return StatusCode(200, successResponse);
        }
    }
}
