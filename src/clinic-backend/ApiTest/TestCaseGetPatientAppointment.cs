using Api.Controllers;
using API.Controllers;
using Dtos;
using Dtos.Appointments;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Moq;
using Repositories.Appointments;
using Services.Appointments;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Xunit;

namespace ApiTest
{
    public class TestCaseGetPatientAppointmentDetail
    {
        private readonly AppointmentController _controller;
        private readonly Mock<GetPatientAppointmentService> _mockService;

        public TestCaseGetPatientAppointmentDetail()
        {
            var inMemorySettings = new Dictionary<string, string> {
                {"ConnectionStrings:DefaultConnection", "Server=dummy;Database=dummy;Trusted_Connection=True;"}
            };
            var configuration = new ConfigurationBuilder().AddInMemoryCollection(inMemorySettings!).Build();

            var repository = new GetPatientAppointmentRepository(configuration);

            _mockService = new Mock<GetPatientAppointmentService>(repository);

            _mockService.Setup(s => s.GetPatientAppointment("APT92C5276", 10))
                        .ReturnsAsync(new DTO_GetPatientAppointmentResponse
                        {
                            AppointmentId = "APT92C5276",
                            DoctorName = "Bac Si A",
                            AppointmentDate = new DateTime(2026, 8, 20),
                            StartTime = new TimeOnly(8, 0, 0),
                            EndTime = new TimeOnly(11, 0, 0),
                            StatusName = "Chờ xác nhận"
                        });

            _controller = new AppointmentController(
                null!,
                null!,
                null!,
                null!,
                _mockService.Object
            );
        }

        private void SetUserContext(string userId, string role)
        {
            var claims = new List<Claim>
            {
                new Claim("id", userId),
                new Claim(ClaimTypes.Role, role)
            };
            var identity = new ClaimsIdentity(claims, "TestAuth");
            var claimsPrincipal = new ClaimsPrincipal(identity);

            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = claimsPrincipal }
            };
        }

        [Fact]
        public async Task lay_thong_tin_lich_kham_thanh_cong()
        {
            SetUserContext("10", "VT-04");
            string targetAppointmentId = "APT92C5276";

            var result = await _controller.GetPatientAppointment(targetAppointmentId);

            var okResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(200, okResult.StatusCode);
            Assert.NotNull(okResult.Value);
        }
    }
}
