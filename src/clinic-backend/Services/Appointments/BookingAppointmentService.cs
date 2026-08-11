using BullMQ;
using Dtos.Appointments;
using Entities;
using Repositories.Appointments;
using StackExchangeRedis = StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Services.Appointments
{
    public class BookingAppointmentService
    {
        private readonly StackExchangeRedis.IConnectionMultiplexer _redis;

        public BookingAppointmentService(StackExchangeRedis.IConnectionMultiplexer redis)
        {
            _redis = redis;
        }

        public async Task<string> EnqueueOrExecuteBooking(int? userId, DTO_AppointmentRequest request)
        {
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
                dateOfBirth = request.DateOfBirth?.ToString("yyyy-MM-dd") ?? string.Empty,
                address = request.Address ?? string.Empty
            };

            var db = _redis.GetDatabase();
            string queueName = "booking-queue";
            string hashKey = $"bull:{queueName}:{jobId}";
            string resultKey = $"job-result:{jobId}";

            await db.HashSetAsync(hashKey, new StackExchangeRedis.HashEntry[]
            {
                new StackExchangeRedis.HashEntry("name", "process-booking"),
                new StackExchangeRedis.HashEntry("data", JsonSerializer.Serialize(jobData)),
                new StackExchangeRedis.HashEntry("opts", "{}"),
                new StackExchangeRedis.HashEntry("timestamp", DateTimeOffset.UtcNow.ToUnixTimeMilliseconds())
            });

            await db.ListRightPushAsync($"bull:{queueName}:wait", jobId);

            await db.KeyDeleteAsync(resultKey);

            return appointmentId;
        }
    }
}
