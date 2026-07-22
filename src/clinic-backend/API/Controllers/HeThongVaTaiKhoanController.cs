using BLL;
using DTO;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace API.Controllers
{
    [Route("auth")]
    [ApiController]
    public class HeThongVaTaiKhoanController : ControllerBase
    {
        BLL_HeThongVaTaiKhoan bllHeThong = new BLL_HeThongVaTaiKhoan();

        [HttpPost("register")]
        public IActionResult DangKyTaiKhoan([FromBody] DTO_NguoiDung user)
        {
            user.KichHoat = 1;
            user.MaVaiTro = "VT-01";

            bool ketQuaDAL = bllHeThong.DangKyTaiKhoan(user, out string thongbao);
            {
                if (ketQuaDAL)
                {
                    return Ok(new
                    {
                        ketQua = ketQuaDAL,
                        tinNhan = thongbao
                    });
                }
                else
                {
                    return BadRequest(new
                    {
                        ketQua = ketQuaDAL,
                        tinNhan = thongbao
                    });
                }
            }
        }
        [HttpPost("login")]
        public IActionResult DangNhap([FromBody] JsonElement user)
        {
            string tenDangNhap = user.GetProperty("tenDangNhap").GetString();
            string matKhau = user.GetProperty("matKhau").GetString();

            var ketQuaUser = bllHeThong.DangNhap(tenDangNhap, matKhau, out string thongbao);

            if(ketQuaUser != null)
            {
                return Ok(new
                {
                    ketQua = ketQuaUser,
                    vaiTro = ketQuaUser.MaVaiTro,
                    idNguoiDung = ketQuaUser.Id,
                    tinNhan = thongbao
                });
            }
            return BadRequest(new
            {
                ketQua = ketQuaUser,
                tinNhan = thongbao
            });
        }
    }
}
