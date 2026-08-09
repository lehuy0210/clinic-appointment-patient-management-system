using DAL;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class BLL_Authentication
    {
        DAL_Authentication dalSystem = new DAL_Authentication();
        public bool Register(DTO_User user, out string message)
        {
            message = "";
            if (string.IsNullOrWhiteSpace(user.Username))
            {
                message = "Tên đăng nhập không được để trống";
                return false;
            }
            if (string.IsNullOrWhiteSpace(user.Password))
            {
                message = "Mật khẩu không được để tróng";
                return false;
            }

            user.Password = BCrypt.Net.BCrypt.HashPassword(user.Password);

            bool result = dalSystem.Register(user);

            if (result == false)
            {
                message = "Tên đăng nhập đã tồn tại";
            }
            else
            {
                message = "Đăng ký thành công";
            }

            return result;
        }

        public DTO_User Login(string userNameOrPhone, string passWord, out string message)
        {
            message = "";

            DTO_User user = dalSystem.Login(userNameOrPhone);

            if (user == null)
            {
                message = "Không tìm thấy thông tin tên đăng nhập hoặc số điện thoại";
                return null;
            }

            if (BCrypt.Net.BCrypt.Verify(passWord, user.Password) == false)
            {
                message = "Mật khẩu không đúng";
                return null;
            }

            message = "Đăng nhập thành công";
            return user;
        }

        public bool updatePassword(int id, string newPassword, out string message)
        {
            message = "";

            if (string.IsNullOrWhiteSpace(newPassword))
            {
                message = "Mật khẩu không được để tróng";
                return false;
            }

            string hashPassword = BCrypt.Net.BCrypt.HashPassword(newPassword);

            bool result = dalSystem.updatePassword(id, hashPassword);

            if (result == true)
            {
                message = "Cập nhật mật khẩu thành công";
                return true;
            }
            else
            {
                message = "Cập nhật mật khẩu thất bại";
                return false;
            }
        }

        public bool deleteAccount(int id, bool isActive, out string message)
        {
            bool result = dalSystem.deleteAccount(id, isActive);

            if (result)
            {
                message = "Xóa tài khoản thành công";
                return true;
            }
            else
            {
                message = "Không tìm thấy tài khoản để xóa";
                return false;
            }
        }

        public bool restoreAccount(int id, bool isActive, out string message)
        {
            bool result = dalSystem.deleteAccount(id, isActive);

            if (result)
            {
                message = "Khôi phục tài khoản thành công";
                return true;
            }
            else
            {
                message = "Không tìm thấy tài khoản để khôi phục";
                return false;
            }
        }
    }
}
