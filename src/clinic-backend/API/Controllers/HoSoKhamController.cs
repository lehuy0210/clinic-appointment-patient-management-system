using BLL;
using DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace API.Controllers
{
    [Route("profile")]
    [ApiController]
    public class HoSoKhamController : ControllerBase
    {
        BLL_HoSoKham bllHeThong = new BLL_HoSoKham();

        [HttpPut]
        public IActionResult CapNhatThongCapNhatThongTinHoSo([FromBody] DTO_BenhNhan hoso)
        {
            bool ketQuaDAL = bllHeThong.CapNhatThongTinHoSo(hoso, out string thongbao);

            if(ketQuaDAL)
            {
                return Ok(new{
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
        [HttpPost("{id}")]
        public IActionResult LapHoSoKham(string id)
        {
                bool ketQuaDAL = bllHeThong.LapHoSoKham(id, out string thongbao);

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
}
