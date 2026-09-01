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

            var db = _redis.GetDatabase();
            long nextSeq = await db.StringIncrementAsync("BookingSequence_LH");
            string appointmentId = $"LH-{nextSeq:D3}";
            string jobId = $"booking-slot-{request.TimeSlotId}-{Guid.NewGuid()}";

            var jobData = new
            {
                appointmentId = appointmentId,
                Id = userId,
                timeSlotId = request.TimeSlotId ?? string.Empty,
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

                if (!response.IsSuccessStatusCode)
                {
                    await db.StringDecrementAsync("BookingSequence_LH");

  
                    var errorContent = await response.Content.ReadAsStringAsync();
                    string exactErrorMessage = "Hệ thống đặt lịch tạm thời gián đoạn. Vui lòng thử lại sau ít phút."; 

                    try
                    {
                        using var jsonDoc = JsonDocument.Parse(errorContent);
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
            }
            catch (HttpRequestException)
            {
                await db.StringDecrementAsync("BookingSequence_LH");
                throw new InvalidOperationException("Hệ thống xử lý ngầm đang tắt hoặc mất kết nối. Vui lòng thử lại sau.");
            }


            return appointmentId;
        }
    }
}
