using Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Doctor;

namespace API.Controllers
{
    [Authorize]
    [Route("api/doctors")]
    [ApiController]
    public class DoctorController : ControllerBase
    {
        private readonly GetDoctorService _getDoctorService;
        private readonly GetSpecialtyService _getSpecialtyService;

        public DoctorController(GetDoctorService getDoctorService, GetSpecialtyService getSpecialtyService)
        {
            _getDoctorService = getDoctorService;
            _getSpecialtyService = getSpecialtyService;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetDoctorsBySpecialtyId([FromQuery] string specialtyId)
        {
            var doctors = await _getDoctorService.GetDoctorsBySpecialtyId(specialtyId);

            var successResponse = new SuccessResponse
            {
                Success = new SuccessDetailInfo
                {
                    Code = "GET_DOCTORS_SUCCESS",
                    Message = "Lấy danh sách bác sĩ thành công",
                    Details = new List<SuccessDetail>
                        {
                            new SuccessDetail { Field = "SpecialtyId", Issue = specialtyId }
                        }
                },
                DataReponse = doctors
            };

            return StatusCode(200, successResponse);
        }

        [HttpGet("specialties")]
        [AllowAnonymous]
        public async Task<IActionResult> GetSpecialtyList()
        {
            var specialties = await _getSpecialtyService.GetSpecialtyList();

            var successResponse = new SuccessResponse
            {
                Success = new SuccessDetailInfo
                {
                    Code = "GET_SPECIALTIES_SUCCESS",
                    Message = "Lấy danh sách chuyên khoa thành công",
                    Details = new List<SuccessDetail>()
                },
                DataReponse = specialties
            };

            return StatusCode(200, successResponse);
        }
    }
}
