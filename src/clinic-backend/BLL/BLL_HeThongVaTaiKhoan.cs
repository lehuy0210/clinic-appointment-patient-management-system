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

        public bool DangKyThongTinBenhNhan(DTO_BenhNhan hoso, out string thongbao)
        {
            thongbao = "";

            if (string.IsNullOrWhiteSpace(hoso.HoTen))
            {
                thongbao = "Họ và tên không được để trống";
                return false;
            }

            if (string.IsNullOrWhiteSpace(hoso.DiaChi))
            {
                thongbao = "Địa chỉ không được để trống";
                return false;
            }

            if (string.IsNullOrWhiteSpace(hoso.SoDienThoai))
            {
                thongbao = "Số điện thoại không được để trống";
                return false;
            }

            if (hoso.SoDienThoai.Length > 11 || char.IsDigit(hoso.SoDienThoai,0) == false)
            {
                thongbao = "Số điện thoại không hợp lệ";
                return false;
            }

            if(string.IsNullOrWhiteSpace(hoso.Email))
            {
                thongbao = "Email không được để trống";
                return false;
            }

            if(hoso.Email.Contains("@") == false)
            {
                thongbao = "Email không hợp lệ";
                return false;
            }

            string ma = "BN-" + hoso.Id.ToString();
            hoso.MaBenhNhan = ma;

            bool kqHeThong = dalHeThong.DangKyThongTinBenhNhan(hoso);

            if(kqHeThong == true)
            {
                thongbao = "Lưu thông tin thành công";
                return true;
            }
            else
            {
                thongbao = "Lưu thọng tin thất bại";
                return false;
            }

        }
    }
}
