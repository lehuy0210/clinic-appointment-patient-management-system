using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;


namespace Dtos
{
    public class DTO_LoginRequest
    {
        [Required(ErrorMessage = "Tên đăng nhập không được để trống")]
        public required string Username { get; set; }
        [Required(ErrorMessage = "Mật khẩu không được để trống")]
        public required string Password { get; set; }
    }

    public class DTO_RegisterRequest
    {
        public required string Username { get; set; }
        public required string Password { get; set; }
        public string RoleId { get; set; } = DTO_Role.UserRole.Patient;
        public bool isActive { get; set; } = true;
    }

    public class DTO_UserInfo
    {
        public int Id { get; set; }
        public required string Username { get; set; }

        public required string Password { get; set; }

        public string? RoleId { get; set; }

        public bool isActive { get; set; }
    }

    public class DTO_LoginResponse
    {
        public int Id { get; set; }
        public string? Username { get; set; }
        public string? RoleId { get; set; }
    }
    public class DTO_UpdatePasswordRequest
    {
        public string? NewPassword { get; set; }
    }
    public class DTO_DeletePasswordRequest
    {
        public int Id { get; set; }
        public bool isActive { get; set; }
    }

    public class DTO_InsertAccountRequest
    {
        [Required(ErrorMessage = "Tên đăng nhập không được để trống")]
        public required string Username { get; set; }
        [Required(ErrorMessage = "Mật khẩu không được để trống")]
        public required string Password { get; set; }
        [Required(ErrorMessage = "Họ tên không được để trống")]
        public required string FullName { get; set; }
        public required string Role { get; set; }
    }

    public class DTO_InsertAccountReponse
    {
        public int Id { get; set; }
        public required string Username { get; set; }
        public required string Password { get; set; }
        public string? RoleId { get; set; }
        public required string FullName { get; set; }
    }
}
