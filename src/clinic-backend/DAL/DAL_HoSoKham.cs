using DTO;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class DAL_HoSoKham : DBConnect
    {
        public bool CapNhatThongTinHoSo(DTO_BenhNhan hoso)
        {
            try
            {
                _conn.Open();

                SqlCommand cmd = new SqlCommand("sp_CapNhatThongTinHoSo", _conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = hoso.Id;
                cmd.Parameters.Add("@MaBenhNhan", SqlDbType.NVarChar, 10).Value = hoso.MaBenhNhan;
                cmd.Parameters.Add("@HoTen", SqlDbType.NVarChar, 50).Value = hoso.HoTen;
                cmd.Parameters.Add("@SoDienThoai", SqlDbType.NVarChar, 15).Value = hoso.SoDienThoai;
                cmd.Parameters.Add("@TienSuBenh", SqlDbType.NVarChar, 100).Value = hoso.TienSuBenh;
                cmd.Parameters.Add("@GioiTinh", SqlDbType.NVarChar, 5).Value = hoso.GioiTinh;
                cmd.Parameters.Add("@DiaChi", SqlDbType.NVarChar, 100).Value = hoso.DiaChi;
                cmd.Parameters.Add("@NgaySinh", SqlDbType.Date).Value = hoso.NgaySinh;
                cmd.Parameters.Add("@DiUng", SqlDbType.NVarChar, 100).Value = hoso.DiUng;
                cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = hoso.Email;


                if (cmd.ExecuteNonQuery() > 0)
                {
                    return true;
                }
            }
            catch (SqlException ex)
            {
                return false;
            }
            finally
            {
                _conn.Close();
            }
            return false;
        }


        public bool KiemTraHoSoTonTai(string maBenhNhan)
        {
            try
            {
                _conn.Open();

                string query = "SELECT COUNT(*) FROM dbo.fn_DanhSachHoSoBenhNhan(@MaBenhNhan)";

                SqlCommand cmd = new SqlCommand(query, _conn);
                cmd.CommandType = CommandType.Text;

                cmd.Parameters.Add("@MaBenhNhan", SqlDbType.NVarChar, 10).Value = maBenhNhan;

                int dem = (int)cmd.ExecuteScalar();

                if (dem > 0)
                {
                    return true;
                }

            }
            catch (SqlException ex)
            {
                return false;
            }
            finally
            {
                _conn.Close();
            }
            return false;
        }

            public bool LapHoSoKham(string maHoSo, string maBenhNhan)
            {
                try
                {
                    _conn.Open();

                    SqlCommand cmd = new SqlCommand("sp_LapHoSoKham", _conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@MaHoSo", SqlDbType.NVarChar, 10).Value = maHoSo;
                    cmd.Parameters.Add("@MaBenhNhan", SqlDbType.NVarChar, 10).Value = maBenhNhan;
                    cmd.Parameters.Add("@KichHoat", SqlDbType.Bit).Value = true;

                    cmd.ExecuteNonQuery();
                    return true;
                }
                catch (SqlException ex)
                {
                    return false;
                }
                finally
                {
                    _conn.Close();
                }
            }
        }
}
