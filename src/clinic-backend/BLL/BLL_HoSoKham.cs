using DAL;
using DTO;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class BLL_HoSoKham
    {
        DAL_HoSoKham dalHeThong = new DAL_HoSoKham();
        public bool CapNhatThongTinHoSo(DTO_BenhNhan hoso, out string thongbao)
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

            if (hoso.SoDienThoai.Length > 11 || char.IsDigit(hoso.SoDienThoai, 0) == false)
            {
                thongbao = "Số điện thoại không hợp lệ";
                return false;
            }

            if (string.IsNullOrWhiteSpace(hoso.Email))
            {
                thongbao = "Email không được để trống";
                return false;
            }

            if (hoso.Email.Contains("@") == false)
            {
                thongbao = "Email không hợp lệ";
                return false;
            }

            string ma = "BN-" + hoso.Id.ToString();
            hoso.MaBenhNhan = ma;

            bool kqHeThong = dalHeThong.CapNhatThongTinHoSo(hoso);

            if (kqHeThong == true)
            {
                thongbao = "Lưu thông tin thành công";
                return true;
            }
            else
            {
                thongbao = "Lưu thông tin thất bại";
                return false;
            }

        }

        public bool LapHoSoKham(string id, out string thongbao)
        {
                thongbao = "";

                string maBenhNhan = "BN-" + id.Trim();
                string maHoSo = "HS-" + id.Trim();

                bool ketQuaThongTin = dalHeThong.KiemTraHoSoTonTai(maBenhNhan);

            if (ketQuaThongTin == false)
            {
                bool ketQuaLapHoSo = dalHeThong.LapHoSoKham(maHoSo, maBenhNhan);

                if (ketQuaLapHoSo == true)
                {
                    thongbao = "Lập hồ sơ khám thành công";
                    return true;
                }
                else
                {
                    thongbao = "Hồ sơ đã tồn tại";
                    return false;
                }
            }

            return false;
        }
    }
}
