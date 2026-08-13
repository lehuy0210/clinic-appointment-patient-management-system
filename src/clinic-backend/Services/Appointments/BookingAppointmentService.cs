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

        //Hàm do AI sinh ra
        public async Task<string> EnqueueOrExecuteBooking(int? userId, DTO_AppointmentRequest request)
        {
            if (request == null)
            {
                throw new ArgumentNullException(nameof(request), "Dữ liệu request từ Controller đang bị null!");
            }

            string appointmentId = $"APT{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";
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

            var response = await _httpClient.PostAsync(requestUri, content);

            if (!response.IsSuccessStatusCode)
            {
                    string errorDetails = await response.Content.ReadAsStringAsync();
                    throw new Exception($"NODE_WORKER_ERROR (Status {response.StatusCode}): {errorDetails}");
            }
            

            var db = _redis.GetDatabase();
            string resultKey = $"job-result:{jobId}";

            int maxAttempts = 50;
            int delayMs = 100;

            for (int i = 0; i < maxAttempts; i++)
            {
                if (await db.KeyExistsAsync(resultKey))
                {
                    string? status = (string?)await db.HashGetAsync(resultKey, "status");
                    string? message = (string?)await db.HashGetAsync(resultKey, "message");

                    if (status == "SUCCESS")
                    {
                        return appointmentId;
                    }
                    else
                    {
                        throw new InvalidOperationException($"DATABASE_ERROR: {message}");
                    }
                }
                await Task.Delay(delayMs);
            }

            throw new InvalidOperationException("TIME_OUT: Hệ thống đang bận, vui lòng thử lại sau.");
        }
    }
}
