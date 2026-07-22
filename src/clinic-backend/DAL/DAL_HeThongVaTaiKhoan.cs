using DTO;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;

namespace DAL
{
    public class DAL_HeThongVaTaiKhoan : DBConnect
    {
        public bool DangKyTaiKhoan(DTO_NguoiDung user)
        {
            try
            {
                _conn.Open();

                string tenProc = "sp_DangKyTaiKhoan";
                SqlCommand cmd = new SqlCommand(tenProc, _conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@TenDangNhap", SqlDbType.NVarChar, 100).Value = user.TenDangNhap;
                cmd.Parameters.Add("@MatKhau", SqlDbType.NVarChar, 100).Value = user.MatKhau;
                cmd.Parameters.Add("@MaVaiTro", SqlDbType.NVarChar, 10).Value = user.MaVaiTro;
                cmd.Parameters.Add("@KichHoat", SqlDbType.Bit).Value = user.KichHoat;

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


        public DTO_NguoiDung DangNhap(string tenDangNhap)
        {
            DTO_NguoiDung user = null;
            try
            {
                _conn.Open();

                string tenProc = "sp_LayThongTinNguoiDung";
                SqlCommand cmd = new SqlCommand(tenProc,_conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@TenDangNhap", tenDangNhap);

                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    user = new DTO_NguoiDung();
                    user.Id = Convert.ToInt32(dr["Id"]);
                    user.TenDangNhap = dr["TenDangNhap"].ToString();
                    user.MatKhau = dr["MatKhau"].ToString();
                    user.MaVaiTro = dr["MaVaiTro"].ToString();
                }

                return user;
            }
            catch (SqlException ex)
            {
                return null;
            }
            finally
            {
                _conn.Close();
            }
        }

        public bool DangKyThongTinBenhNhan(DTO_BenhNhan hoso)
        {
            try
            {
                _conn.Open();

                SqlCommand cmd = new SqlCommand("sp_DangKyThongTinBenhNhan", _conn);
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


                if(cmd.ExecuteNonQuery() > 0)
                {
                    return true;
                }
            }
            catch (Exception ex)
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

                if(dem > 0)
                {
                    return true;
                }

            }
            catch(SqlException ex)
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

                if (cmd.ExecuteNonQuery() > 0)
                {
                    return true;
                }
            }
            catch(SqlException ex)
            {
                return false;
            }
            finally
            {
                _conn.Close();
            }
            return false;
        }
    }
}
