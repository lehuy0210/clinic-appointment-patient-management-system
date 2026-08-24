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
        User_Already_Exists = 1003,
        [Description("Tài khoản không tồn tại")]
        Account_Not_Found = 1004,
        [Description("Email này đã được sử dụng bởi bệnh nhân khác.")]
        Email_Already_Exists = 2601,
        [Description("Số điện thoại này đã được sử dụng bởi bệnh nhân khác.")]
        Phone_Already_Exists = 2602,
    }
}
