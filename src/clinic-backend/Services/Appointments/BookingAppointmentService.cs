using BullMQ.Redis;
using Dtos.Appointments;
using Microsoft.Extensions.Configuration;
using StackExchange.Redis; 
using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Reflection.Metadata;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Services.Appointments
{
    public class BookingAppointmentService
    {
        private readonly IConnectionMultiplexer _redis;
        private readonly IConfiguration _configuration;
        private readonly HttpClient _httpClient;

        public BookingAppointmentService(IConnectionMultiplexer redis, IConfiguration configuration, HttpClient httpClient)
        {
            _redis = redis;
            _configuration = configuration;
            _httpClient = httpClient;
        }

        // FR-10: Đặt lịch khám.
        // UC: TestCaseBookingAppointment
        public async Task<string> EnqueueOrExecuteBooking(int? userId, DTO_AppointmentRequest request)
        {
            if (request == null)
            {
                throw new ArgumentNullException(nameof(request), "Dữ liệu request từ Controller đang bị null!");
            }

            string jobId = $"booking-slot-{request.TimeSlotId}-{Guid.NewGuid()}";

            var jobData = new
            {
                appointmentId = (string?)null,
                Id = userId,
                timeSlotId = request.TimeSlotId?.Trim() ?? string.Empty,
                statusId = "S-01",
                medicalHistory = request.MedicalHistory ?? string.Empty,
                fullName = request.FullName ?? string.Empty,
                phoneNumber = request.PhoneNumber ?? string.Empty,
                email = request.Email ?? string.Empty,
                gender = request.Gender ?? string.Empty,
                dateOfBirth = request.DateOfBirth?.ToString("yyyy-MM-dd"),
                address = request.Address ?? string.Empty
            };

            string nodeBaseUrl = _configuration["WorkerConfig:InternalNodeUrl"]
                ?? throw new InvalidOperationException("Thiếu cấu hình WorkerConfig:InternalNodeUrl ở appsettings");

            var requestUri = new Uri(new Uri(nodeBaseUrl), "api/internal/enqueue");

            var payload = new { JobId = jobId, Data = jobData };
            var content = new StringContent(
                    JsonSerializer.Serialize(payload),
                    Encoding.UTF8,
                    "application/json"
                );

            try
            {
                var response = await _httpClient.PostAsync(requestUri, content);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    string exactErrorMessage = "Hệ thống đặt lịch tạm thời gián đoạn. Vui lòng thử lại sau ít phút.";

                    try
                    {
                        using var jsonDoc = JsonDocument.Parse(responseContent);
                        if (jsonDoc.RootElement.TryGetProperty("message", out var msgElement))
                        {
                            exactErrorMessage = msgElement.GetString() ?? exactErrorMessage;
                        }
                    }
                    catch
                    {
                    }

                    throw new InvalidOperationException(exactErrorMessage);
                }

                using var successDoc = JsonDocument.Parse(responseContent);
                string finalAppointmentId = "LH-UNKNOWN";
                var root = successDoc.RootElement;

                if (root.TryGetProperty("appointmentId", out var directId) && directId.ValueKind == JsonValueKind.String)
                {
                    finalAppointmentId = directId.GetString() ?? "LH-UNKNOWN";
                }
                else if (root.TryGetProperty("success", out var successObj))
                {
                    if (successObj.ValueKind == JsonValueKind.Object &&
                        successObj.TryGetProperty("details", out var detailsElement) &&
                        detailsElement.ValueKind == JsonValueKind.Array)
                    {
                        foreach (var detail in detailsElement.EnumerateArray())
                        {
                            if (detail.TryGetProperty("field", out var fieldProp) &&
                                fieldProp.GetString() == "appointmentId" &&
                                detail.TryGetProperty("issue", out var issueProp))
                            {
                                finalAppointmentId = issueProp.GetString() ?? "LH-UNKNOWN";
                                break;
                            }
                        }
                    }
                    else if (successObj.ValueKind == JsonValueKind.String)
                    {
                        finalAppointmentId = successObj.GetString() ?? "LH-UNKNOWN";
                    }
                }
                else if (root.TryGetProperty("appointmentId", out var rootApptId))
                {
                    finalAppointmentId = rootApptId.GetString() ?? "LH-UNKNOWN";
                }

                return finalAppointmentId;
            }
            catch (HttpRequestException)
            {
                throw new InvalidOperationException("Hệ thống xử lý ngầm đang tắt hoặc mất kết nối. Vui lòng thử lại sau.");
            }

        }
    }
}
