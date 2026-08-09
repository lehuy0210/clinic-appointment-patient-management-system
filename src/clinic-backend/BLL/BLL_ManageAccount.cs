using DAL;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class BLL_ManageAccount
    {
        IAccountDAL dalSystem = new DAL_ManageAccount();

        public bool insertAccount(DTO_User user, out string message)
        {
            if (string.IsNullOrWhiteSpace(user.Username))
            {
                message = "Tên đăng nhập không được để trống!";
                return false;
            }

            if (string.IsNullOrWhiteSpace(user.Password))
            {
                message = "Mật khẩu không được để trống!";
                return false;
            }

            user.isActive = true;
            user.Password = BCrypt.Net.BCrypt.HashPassword(user.Password);

            if (user.RoleId == "VT-01" && user is DTO_Admin admin)
            {
                admin.AdminId = dalSystem.GenerateNewId(user.RoleId, "AD");
            }
            else if(user.RoleId == "VT-02" && user is DTO_Doctor doctor)
            {
                doctor.DoctorId = dalSystem.GenerateNewId(user.RoleId, "BS");
            }
            else if(user.RoleId == "VT-03" && user is DTO_Receptionist receptionist)
            {
                receptionist.ReceptionistId = dalSystem.GenerateNewId(user.RoleId, "LT");
            }

            bool result = dalSystem.insertAccount(user);

            if (result)
            {
                message = "Thêm tài khoản nhân viên thành công!";
                return true;
            }
            else
            {

                message = "Thêm tài khoản nhân viên thất bại!";
                return false;
            }
        }
    }
}
