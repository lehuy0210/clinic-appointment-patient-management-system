using DTO;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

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

    }
}
