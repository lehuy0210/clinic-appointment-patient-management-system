using Dtos;
using Dtos.Appointments;
using Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Services.Appointments;
using System.Security.Claims;
using static Dtos.DTO_Role;

namespace Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/v1/appointments")]
    public class AppointmentController : ControllerBase
    {
        private readonly BookingAppointmentService _bookingAppointmentService;
        private readonly CancelAppointmentService _serviceCancelAppointment;
        private readonly UpdateAppointmentService _serviceUpdateAppointment;
        private readonly ConfirmAppointmentService _serviceConfirmAppointment;
        private readonly GetPatientAppointmentService _serviceGetPatientAppointment;
        public AppointmentController(BookingAppointmentService bookingAppointmentService, CancelAppointmentService cancelAppointmentService, UpdateAppointmentService serviceUpdateAppointment, ConfirmAppointmentService serviceConfirmAppointment, GetPatientAppointmentService serviceGetPatientAppointment)
        {
            _bookingAppointmentService = bookingAppointmentService;
            _serviceCancelAppointment = cancelAppointmentService;
            _serviceUpdateAppointment = serviceUpdateAppointment;
            _serviceConfirmAppointment = serviceConfirmAppointment;
            _serviceGetPatientAppointment = serviceGetPatientAppointment;
        }
        [HttpPost]
        [AllowAnonymous]
        // FR-10: Đặt lịch khám.
        // UC: TestCaseBookingAppointment
        public async Task<IActionResult> CreateBooking([FromBody] DTO_AppointmentRequest request)
        {
            var userIdClaim = User.FindFirst("id")?.Value ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            int? currentUserId = null;

            if (!string.IsNullOrWhiteSpace(userIdClaim))
            {
                if (!int.TryParse(userIdClaim, out int parsedUserId))
                {
                    throw new ArgumentException("UNAUTHORIZED: Session không hợp lệ hoặc đã hết hạn.");
                }
                currentUserId = parsedUserId;
            }

            if (!ModelState.IsValid)
            {
                var fieldOrder = new[] { "fullName", "phoneNumber", "email", "gender", "dateOfBirth", "address", "timeSlotId" };

                string? firstErrorMessage = null;

                foreach (var field in fieldOrder)
                {
                    if (ModelState.TryGetValue(field, out var entry) && entry?.Errors?.Count > 0)
                    {
                        firstErrorMessage = entry.Errors[0].ErrorMessage;
                        break;
                    }
                }

                firstErrorMessage ??= ModelState.Values
                    .Where(v => v?.Errors?.Count > 0)
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .FirstOrDefault() ?? "Dữ liệu không hợp lệ.";

                return BadRequest(new ErrorResponse
                {
                    Error = new ErrorDetailInfo
                    {
                        Code = "VALIDATION_ERROR",
                        Message = firstErrorMessage
                    }
                });
            }

            var appointmentId = await _bookingAppointmentService.EnqueueOrExecuteBooking(currentUserId, request);

            var successResponse = new SuccessResponse
            {
                Success = new SuccessDetailInfo
                {
                    Code = "BOOKING_APPOINTMENT_SUCCESS",
                    Message = "Đặt lịch khám thành công.",
                    Details = new List<SuccessDetail>
                    {
                        new SuccessDetail { Field = "appointmentId", Issue = appointmentId }
                    }
                }
            };

            return StatusCode(200, successResponse);

        }

        [Authorize(Roles = "VT-03")]
        [HttpPut("cancel")]
        // FR-12: Hủy lịch khám.
        // UC: TestCaseCancelAppointment
        public async Task<IActionResult> CancelAppointment([FromBody] DTO_CancelAppointmentRequest request)
        {
            var userIdClaim = User.FindFirst("id")?.Value ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdClaim, out int currentUserId))
            {
                throw new ArgumentException("UNAUTHORIZED: Session không hợp lệ hoặc đã hết hạn.");
            }

            await _serviceCancelAppointment.CancelAppointment(request, currentUserId);

            var successResponse = new SuccessResponse
            {
                Success = new SuccessDetailInfo
                {
                    Code = "CANCEL_APPOINTMENT_SUCCESS",
                    Message = "Hủy lịch khám thành công.",
                    Details = new List<SuccessDetail>
                    {
                         new SuccessDetail { Field = "appointmentId", Issue = request.AppointmentId }
                    }
                }
            };

            return StatusCode(200, successResponse);
        }

        [Authorize(Roles = "VT-03")]
        [HttpPut("update")]
        // FR-13: Cập nhật lịch khám.
        // UC: TestCaseUpdateAppointment
        public async Task<IActionResult> UpdateBooking([FromBody] DTO_UpdateAppointmentRequest request)
        {
            var userIdClaim = User.FindFirst("id")?.Value ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdClaim, out int currentUserId))
            {
                throw new ArgumentException("UNAUTHORIZED: Session không hợp lệ hoặc đã hết hạn.");
            }

            var newAppointmentId = await _serviceUpdateAppointment.UpdateAppointment(request, currentUserId);

            var successResponse = new SuccessResponse
            {
                Success = new SuccessDetailInfo
                {
                    Code = "UPDATE_APPOINTMENT_SUCCESS",
                    Message = "Cập nhật lịch khám thành công.",
                    Details = new List<SuccessDetail>
                {
                    new SuccessDetail { Field = "oldAppointmentId", Issue = request.OldAppointmentId },
                    new SuccessDetail { Field = "newAppointmentId", Issue = newAppointmentId }
                }
                }
            };

            return StatusCode(200, successResponse);
        }

        [Authorize(Roles = "VT-02, VT-03")]
        [HttpPatch]
        // FR-14: Xác nhận lịch hẹn.
        // UC: TestCaseConfirmAppointment
        public async Task<IActionResult> ConfirmAppointment([FromBody] DTO_ConfirmAppointmentRequest request)
        {
            var userIdClaim = User.FindFirst("id")?.Value ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdClaim, out int currentUserId))
            {
                throw new ArgumentException("UNAUTHORIZED: Session không hợp lệ hoặc đã hết hạn.");
            }

            await _serviceConfirmAppointment.ConfirmAppointment(request, currentUserId);

            string responseMessage = "";
            if (User.IsInRole("VT-03"))
            {
                responseMessage = "Xác nhận lịch hẹn thành công.";
            }
            else if (User.IsInRole("VT-02"))
            {
                responseMessage = "Xác nhận lịch khám thành công.";
            }

            var successResponse = new SuccessResponse
            {
                Success = new SuccessDetailInfo
                {
                    Code = "CONFIRM_APPOINTMENT_SUCCESS",
                    Message = responseMessage,
                    Details = new List<SuccessDetail>
            {
                new SuccessDetail { Field = "appointmentId", Issue = request.AppointmentId },
                new SuccessDetail { Field = "newStatusId", Issue = request.NewStatusId }
            }
                }
            };

            return StatusCode(200, successResponse);
        }

        [Authorize(Roles = "VT-04")]
        [HttpGet("{id}")]
        // FR-11: Xem lịch khám.
        // UC: TestCaseGetPatientAppointment
        public async Task<IActionResult> GetPatientAppointment(string id)
        {
            var userIdClaim = User.FindFirst("id")?.Value ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdClaim, out int currentUserId))
            {
                throw new ArgumentException("UNAUTHORIZED: Session không hợp lệ hoặc đã hết hạn.");
            }

            var appointment = await _serviceGetPatientAppointment.GetPatientAppointment(id, currentUserId);

            var successResponse = new SuccessResponse
            {
                Success = new SuccessDetailInfo
                {
                    Code = "GET_PATIENT_APPOINTMENT_SUCCESS",
                    Message = "Lấy thông tin lịch khám thành công",
                    Details = new List<SuccessDetail>
                    {
                        new SuccessDetail
                        {
                            Field = "Id", Issue = currentUserId.ToString()
                        },
                        new SuccessDetail
                        {
                            Field = "AppointmentId", Issue = id
                        }
                    }
                },
                DataReponse = appointment
            };
            return StatusCode(200, successResponse);

        }

        [Authorize(Roles = "VT-04")]
        [HttpGet]
        // FR-11: Xem lịch khám.
        // UC: TestCaseGetPatientAppointment
        public async Task<IActionResult> GetAllPatientAppointments()
        {
            var userIdClaim = User.FindFirst("id")?.Value ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdClaim, out int currentUserId))
            {
                throw new ArgumentException("UNAUTHORIZED: Session không hợp lệ hoặc đã hết hạn.");
            }

            var appointments = await _serviceGetPatientAppointment.GetAllPatientAppointments(currentUserId);

            var successResponse = new SuccessResponse
            {
                Success = new SuccessDetailInfo
                {
                    Code = "GET_ALL_APPOINTMENTS_SUCCESS",
                    Message = "Lấy danh sách lịch khám thành công",
                    Details = new List<SuccessDetail>
                    {
                         new SuccessDetail { Field = "UserId", Issue = currentUserId.ToString() }
                    }
                },
                DataReponse = appointments
            };

            return StatusCode(200, successResponse);
        }

        [Authorize(Roles = "VT-02,VT-03")]
        [HttpGet("all")]
        // FR-11: Xem lịch khám.
        // UC: TestCaseGetPatientAppointment
        public async Task<IActionResult> GetAllAppointments()
        {
            var appointments = await _serviceGetPatientAppointment.GetAllAppointments();

            var successResponse = new SuccessResponse
            {
                Success = new SuccessDetailInfo
                {
                    Code = "GET_ALL_APPOINTMENTS_SUCCESS",
                    Message = "Lấy toàn bộ danh sách lịch khám thành công",
                    Details = new List<SuccessDetail>()
                },
                DataReponse = appointments
            };

            return StatusCode(200, successResponse);
        }
    }
}
