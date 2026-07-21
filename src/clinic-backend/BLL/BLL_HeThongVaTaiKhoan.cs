using DAL;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class BLL_HeThongVaTaiKhoan
    {
        DAL_HeThongVaTaiKhoan dalHeThong = new DAL_HeThongVaTaiKhoan();
        public bool DangKyTaiKhoan(DTO_NguoiDung user, out string thongbao)
        {
            thongbao = "";
            if(string.IsNullOrWhiteSpace(user.TenDangNhap))
            {
                thongbao = "Tên đăng nhập không được để trống";
                return false;
            }
            if(string.IsNullOrWhiteSpace(user.MatKhau))
            {
                thongbao = "Mật khẩu không được để tróng";
                return false;
            }

            user.MatKhau = BCrypt.Net.BCrypt.HashPassword(user.MatKhau);

            bool kqHeThong = dalHeThong.DangKyTaiKhoan(user);

            if(kqHeThong == false)
            {
                thongbao = "Tên đăng nhập đã tồn tại";
            }
            else
            {
                thongbao = "Đăng ký thành công";
            }

            return kqHeThong;
        }
    }
}
