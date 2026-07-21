using BLL;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HeThongVaTaiKhoanController : ControllerBase
    {
        BLL_HeThongVaTaiKhoan bllHeThong = new BLL_HeThongVaTaiKhoan();

        [HttpPost]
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
                        ketQuaDAL = true,
                        tinNhan = thongbao
                    });
                }
                else
                {
                    return BadRequest(new
                    {
                        ketQuaDAL = false,
                        tinNhan = thongbao
                    });
                }
            }
        }
    }
}
