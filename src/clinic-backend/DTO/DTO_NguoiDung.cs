using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class DTO_NguoiDung
    {
        public int Id { get; set; }
        public string TenDangNhap { get; set; }
        public string MatKhau { get; set; }
        public string MaVaiTro { get; set; }
        public int KichHoat { get; set; }
    }

    public class DTO_BacSi : DTO_NguoiDung
    {
        public string MaBacSi { get; set; }
        public string TenBacSi { get; set; }
        public string MaChuyenKhoa { get; set; }
    }

    public class DTO_LeTan : DTO_NguoiDung
    {
        public string MaLeTan { get; set; }
        public string TenLeTan { get; set; }
    }

    public class DTO_QuanTri : DTO_NguoiDung
    {
        public string MaQuanTri { get; set; }
        public string TenQuanTri { get; set; }
    }

    public class DTO_BenhNhan : DTO_NguoiDung
    {
        public string MaBenhNhan { get; set; }
        public string HoTen { get; set; }
        public string SoDienThoai { get; set; }
        public string TienSuBenh { get; set; }
        public string GioiTinh { get; set; }
        public string DiaChi { get; set; }
        public string Email { get; set; }

        public string DiUng { get; set; }
        public DateOnly NgaySinh { get; set; }
    }
}
