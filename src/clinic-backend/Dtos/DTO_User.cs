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
        public string? RoleId { get; set; }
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
        public int Id { get; set; }
        public string? NewPassword { get; set; }
    }
    public class DTO_DeleteAccountRequest
    {
        public int Id { get; set; }
    }

    public class DTO_InsertAccountRequest
    {
        [Required(ErrorMessage = "Tên đăng nhập không được để trống")]
        public required string Username { get; set; }
        [Required(ErrorMessage = "Mật khẩu không được để trống")]
        public required string Password { get; set; }
        [Required(ErrorMessage = "Họ tên không được để trống")]
        public required string FullName { get; set; }

        [Required(ErrorMessage = "Email không được để trống")]
        [EmailAddress(ErrorMessage = "Email không đúng định dạng.")]
        public required string Email { get; set; }
        public required string Role { get; set; }
    }

    public class DTO_InsertAccountReponse
    {
        public int Id { get; set; }
        public required string Username { get; set; }
        public required string Password { get; set; }
        public required string Email { get; set; }
        public string? RoleId { get; set; }
        public required string FullName { get; set; }
    }

    public class DTO_UserListItemResponse
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string RoleId { get; set; } = string.Empty;
        public string RoleName { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public string FullName { get; set; } = string.Empty;
    }
}
