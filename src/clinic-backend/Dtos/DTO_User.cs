using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;


namespace Dtos
{
    public class DTO_LoginRequest
    {
        public required string Username { get; set; }
        public required string Password { get; set; }
    }

    public class DTO_RegisterRequest
    {
        public required string Username { get; set; }
        public required string Password { get; set; }

        public string RoleId { get; set; } = "VT-04";
        public bool isActive { get; set; } = true;
    }

}
