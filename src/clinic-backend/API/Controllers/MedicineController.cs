using Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Medicines;

namespace API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/v1/medicines")]
    public class MedicineController : ControllerBase
    {
        private readonly GetMedicineListService _getMedicineListService;
        public MedicineController(GetMedicineListService getMedicineListService)
        {
            _getMedicineListService = getMedicineListService;
        }

        [Authorize(Roles = "VT-02")]
        [HttpGet]
        // FR-16: Xem danh mục thuốc khi kê đơn.
        // UC: TestCaseCreatePrescription
        public async Task<IActionResult> GetMedicineList()
        {
            var medicines = await _getMedicineListService.GetMedicineList();

            var successResponse = new SuccessResponse
            {
                Success = new SuccessDetailInfo
                {
                    Code = "GET_MEDICINES_SUCCESS",
                    Message = "Lấy danh sách thuốc thành công",
                    Details = new List<SuccessDetail>()
                },
                DataReponse = medicines
            };

            return StatusCode(200, successResponse);
        }
    }
}
