using Dtos;
using Entities;
using Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class AuthenticationService
    {
        private readonly AuthenticationRepository _authRepository;

        public AuthenticationService(AuthenticationRepository authRepository)
        {
            _authRepository = authRepository;
        }
        public void Register(DTO_RegisterRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Username))
            {
                throw new ArgumentException("Tên tài khoản không được để trống");
            }

            if (string.IsNullOrWhiteSpace(request.Password))
            {
                throw new ArgumentException("Mật khẩu không được đễ trống");
            }

            string hashedPassword = BCrypt.Net.BCrypt.HashPassword(request.Password);

            request.Password = hashedPassword;

            _authRepository.Register(request);
        }

        public DTO_LoginResponse Login(DTO_LoginRequest request)
        {
            var userInfo = _authRepository.Login(request);

            if (userInfo == null)
            {
                throw new ArgumentException("Thông tin tài khoản không tìm thấy");
            }

            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(request.Password, userInfo.Password);

            if (isPasswordValid == false)
            {
                throw new ArgumentException("Mật khẩu không chính xác");
            }

            return new DTO_LoginResponse
            {
                Id = userInfo.Id,
                Username = userInfo.Username,
                RoleId = userInfo.RoleId
            };
        }

        public void UpdatePassword(int id, DTO_UpdatePasswordRequest request, out string username)
        {
            if (string.IsNullOrWhiteSpace(request.NewPassword))
            {
                throw new ArgumentException("Mật khẩu mới không được để trống");
            }

            string hashedNewPassword = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);

            _authRepository.UpdatePassword(id, hashedNewPassword, out username);
        }

        public void DeleteAccount(int id, bool isActive)
        {
            _authRepository.DeleteAccount(id, isActive);
        }
    }
}
