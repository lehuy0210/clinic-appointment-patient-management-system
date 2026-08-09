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
                SqlCommand cmd = new SqlCommand(tenProc, _conn);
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
                    user.KichHoat = Convert.ToInt32(dr["KichHoat"]);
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

        public bool CapNhatMatKhau(int id, string matKhauMoi)
        {
            try
            {
                _conn.Open();

                string tenProc = "sp_CapNhatMatKhau";
                SqlCommand cmd = new SqlCommand(tenProc,_conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                cmd.Parameters.Add("@MatKhau", SqlDbType.NVarChar, 100).Value = matKhauMoi;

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

        public bool XoaTaiKhoan(int id, int kichHoat)
        {
            try
            {
                _conn.Open();

                string tenProc = "sp_XoaTaiKhoan";
                SqlCommand cmd = new SqlCommand(tenProc, _conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                cmd.Parameters.Add("@KichHoat", SqlDbType.Bit).Value = kichHoat;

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
    }
}
