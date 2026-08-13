using Dtos.Appointments;
using Microsoft.Extensions.Configuration;
using Moq;
using Moq.Protected;
using StackExchange.Redis;
using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using Services.Appointments;

namespace ApiTest
{
    public class TestCaseBookingAppointment
    {
        private readonly Mock<IConnectionMultiplexer> _mockRedis;
        private readonly Mock<IDatabase> _mockDatabase;
        private readonly Mock<IConfiguration> _mockConfiguration;
        private readonly Mock<HttpMessageHandler> _mockHttpMessageHandler;
        private readonly BookingAppointmentService _bookingService;

        public TestCaseBookingAppointment()
        {
            _mockRedis = new Mock<IConnectionMultiplexer>();
            _mockDatabase = new Mock<IDatabase>();
            _mockConfiguration = new Mock<IConfiguration>();
            _mockHttpMessageHandler = new Mock<HttpMessageHandler>();

            _mockRedis
                .Setup(r => r.GetDatabase(It.IsAny<int>(), It.IsAny<object>()))
                .Returns(_mockDatabase.Object);

            const string FakeWorkerUrl = "http://internal-worker-service/";
            _mockConfiguration
                .Setup(c => c["WorkerConfig:InternalNodeUrl"])
                .Returns(FakeWorkerUrl);

            var httpClient = new HttpClient(_mockHttpMessageHandler.Object)
            {
                BaseAddress = new Uri(FakeWorkerUrl)
            };

            _bookingService = new BookingAppointmentService(_mockRedis.Object, _mockConfiguration.Object, httpClient);
        }

        [Fact]
        public async Task test_dat_lich_kham_thanh_cong_dang_nhap_tai_khoan()
        {
            int? userId = 10;
            var request = new DTO_AppointmentRequest
            {
                TimeSlotId = "TS8100005"
            };

            _mockHttpMessageHandler
                .Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>()
                )
                .ReturnsAsync(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.OK,
                    Content = new StringContent("{\"status\":\"ok\"}")
                });

            _mockDatabase
                .Setup(db => db.KeyExistsAsync(It.IsAny<RedisKey>(), CommandFlags.None))
                .ReturnsAsync(true);

            _mockDatabase
                .Setup(db => db.HashGetAsync(It.IsAny<RedisKey>(), "status", CommandFlags.None))
                .ReturnsAsync("SUCCESS");

            var result = await _bookingService.EnqueueOrExecuteBooking(userId, request);

            Assert.NotNull(result);
            Assert.StartsWith("APT", result);
        }
    }
}
