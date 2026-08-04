using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dtos
{
    public enum DTO_ErrorCode
    {
        [Description("Tài khoản đã tồn tại")]
        User_Already_Exists = 1003

    }
}
