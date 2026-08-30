using Repositories;
using Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class AccountManagementService
    {
        private readonly AccountManagementRepository _accountManagementRepository;

        public AccountManagementService(AccountManagementRepository accountManagementRepository)
        {
            _accountManagementRepository = accountManagementRepository;
        }
        // FR-04: Quản lý tài khoản.
        // UC: TestCaseManagementAccount
        public DTO_InsertAccountReponse InsertAccount(DTO_InsertAccountRequest request, string role)
        {
            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(request.Password);
            string roleId = string.Empty;

            switch (role)
            {
                case "VT-01":
                    {
                        roleId = DTO_Role.UserRole.Admin;
                        break;
                    }
                case "VT-02":
                    {
                        roleId = DTO_Role.UserRole.Doctor;
                        break;
                    }
                case "VT-03":
                    {
                        roleId = DTO_Role.UserRole.Receptionist;
                        break;
                    }
            }

            int newAccountId = _accountManagementRepository.InsertAccount(request, hashedPassword, roleId);

            return new DTO_InsertAccountReponse
            {
                Id = newAccountId,
                Username = request.Username,
                Password = hashedPassword,
                Email = request.Email,
                RoleId = roleId,
                FullName = request.FullName
            };
        }

        // FR-04: Xem danh sách tài khoản đang hoạt động.
        // UC: TestCaseManagementAccount
        public async Task<List<DTO_UserListItemResponse>> GetUsersIsActiveListAsync()
        {
            return await _accountManagementRepository.GetUsersIsActiveListAsync();
        }
    }
}
