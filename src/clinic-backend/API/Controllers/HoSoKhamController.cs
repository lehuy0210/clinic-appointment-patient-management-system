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
            bool ketQuaBLL = bllHeThong.CapNhatThongTinHoSo(hoso, out string thongbao);

            if(ketQuaBLL)
            {
                return Ok(new{
                    ketQua = ketQuaBLL,
                    tinNhan = thongbao
                });
            }
            else
            {
                return BadRequest(new
                {
                    ketQua = ketQuaBLL,
                    tinNhan = thongbao
                });
            }
        }
        [HttpPost("{id}")]
        public IActionResult LapHoSoKham(string id)
        {
                bool ketQuaBLL = bllHeThong.LapHoSoKham(id, out string thongbao);

                if (ketQuaBLL)
                {
                    return Ok(new
                    {
                        ketQua = ketQuaBLL,
                        tinNhan = thongbao
                    });
                }
                else
                {
                    return BadRequest(new
                    {
                        ketQua = ketQuaBLL,
                        tinNhan = thongbao
                    });
                }
        }
    }
}
