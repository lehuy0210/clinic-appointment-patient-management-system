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
            if (string.IsNullOrWhiteSpace(user.TenDangNhap))
            {
                thongbao = "Tên đăng nhập không được để trống";
                return false;
            }
            if (string.IsNullOrWhiteSpace(user.MatKhau))
            {
                thongbao = "Mật khẩu không được để tróng";
                return false;
            }

            user.MatKhau = BCrypt.Net.BCrypt.HashPassword(user.MatKhau);

            bool kqHeThong = dalHeThong.DangKyTaiKhoan(user);

            if (kqHeThong == false)
            {
                thongbao = "Tên đăng nhập đã tồn tại";
            }
            else
            {
                thongbao = "Đăng ký thành công";
            }

            return kqHeThong;
        }

        public DTO_NguoiDung DangNhap(string tenDangNhap, string matKhau, out string thongbao)
        {
            thongbao = "";

            DTO_NguoiDung user = dalHeThong.DangNhap(tenDangNhap);

            if (user == null)
            {
                thongbao = "Không tìm thấy thông tin tên đăng nhập";
                return null;
            }

            if (BCrypt.Net.BCrypt.Verify(matKhau, user.MatKhau) == false)
            {
                thongbao = "Mật khẩu không đúng";
                return null;
            }

            thongbao = "Đăng nhập thành công";
            return user;
        }

        public bool CapNhatMatKhau(int id, string matKhauMoi, out string thongbao)
        {
            thongbao = "";

            if (string.IsNullOrWhiteSpace(matKhauMoi))
            {
                thongbao = "Mật khẩu không được để tróng";
                return false;
            }

            string matKhauMaHoa = BCrypt.Net.BCrypt.HashPassword(matKhauMoi);

            bool kqHeThong = dalHeThong.CapNhatMatKhau(id, matKhauMaHoa);

            if (kqHeThong == true)
            {
                thongbao = "Cập nhật mật khẩu thành công";
                return true;
            }
            else
            {
                thongbao = "Cập nhật mật khẩu thất bại";
                return false;
            }
        }

        public bool XoaTaiKhoan(int id, int kichHoat, out string thongbao)
        {
            bool kqHeThong = dalHeThong.XoaTaiKhoan(id, kichHoat);

            if (kqHeThong)
            {
                thongbao = "Xóa tài khoản thành công";
                return true;
            }
            else
            {
                thongbao = "Xóa tài khoản thất bại";
                return false;
            }
        }
    }
}
