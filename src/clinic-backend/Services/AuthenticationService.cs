using Dtos;
using Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Repositories;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class AuthenticationService
    {
        private readonly AuthenticationRepository _authRepository;
        private readonly IConfiguration _configuration;

        public AuthenticationService(AuthenticationRepository authRepository, IConfiguration configuration)
        {
            _authRepository = authRepository;
            _configuration = configuration;
        }


        // FR-01: Đăng nhập.
        // UC: TestCaseLogin
        public string GenerateJwtToken(DTO_LoginResponse user)
        {
            var jwtSettings = _configuration.GetSection("Jwt");
            var key = Encoding.UTF8.GetBytes(jwtSettings["Key"] ?? throw new InvalidOperationException("JWT Key không tìm thấy"));

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.Username ?? string.Empty),
                new Claim(ClaimTypes.Role, user.RoleId ?? string.Empty),
                new Claim("id", user.Id.ToString())
            };

            double expireMinutes = 60;
            if (double.TryParse(jwtSettings["ExpireMinutes"], out var parsedMinutes) && parsedMinutes > 0)
            {
                expireMinutes = parsedMinutes;
            }

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                NotBefore = DateTime.UtcNow,
                Expires = DateTime.UtcNow.AddMinutes(expireMinutes),
                Issuer = jwtSettings["Issuer"],
                Audience = jwtSettings["Audience"],
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }

        // FR-02: Đăng ký tài khoản.
        // UC: TestCaseRegister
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

        // FR-01: Đăng nhập.
        // UC: TestCaseLogin
        public DTO_LoginResponse Login(DTO_LoginRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Username))
            {
                throw new ArgumentException("Tên tài khoản không được để trống");
            }
            if (string.IsNullOrWhiteSpace(request.Password))
            {
                throw new ArgumentException("Mật khẩu không được để trống");
            }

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

        // FR-03: Cập nhật mật khẩu.
        // UC: TestCaseManagementAccount
        public void UpdatePassword(int id, DTO_UpdatePasswordRequest request, out string username)
        {
            if (string.IsNullOrWhiteSpace(request.NewPassword))
            {
                throw new ArgumentException("Mật khẩu mới không được để trống");
            }

            string hashedNewPassword = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);

            _authRepository.UpdatePassword(id, hashedNewPassword, out username);
        }

        // FR-04: Xóa tài khoản.
        // UC: TestCaseManagementAccount
        public void DeleteAccount(int id, bool isActive)
        {
            _authRepository.DeleteAccount(id, isActive);
        }
    }
}
