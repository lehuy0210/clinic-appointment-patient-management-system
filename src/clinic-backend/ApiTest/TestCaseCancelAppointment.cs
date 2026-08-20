using Dtos.Appointments;
using Microsoft.Extensions.Configuration;
using Moq;
using Repositories.Appointments;
using Services.Appointments;
using System.Threading.Tasks;
using Xunit;

namespace ApiTest
{
    public class TestCaseCancelAppointment
    {
        private readonly Mock<CancelAppointmentRepository> _mockRepo;
        private readonly CancelAppointmentService _cancelService;

        public TestCaseCancelAppointment()
        {
            var mockConfig = new Mock<IConfiguration>();

            _mockRepo = new Mock<CancelAppointmentRepository>(mockConfig.Object)
            {
                CallBase = true
            };

            mockConfig.Setup(c => c.GetSection("ConnectionStrings")["DefaultConnection"])
                      .Returns("Server=fake;Database=fake;");

            _cancelService = new CancelAppointmentService(_mockRepo.Object);
        }

        [Fact]
        public async Task test_huy_lich_kham_thanh_cong()
        {
            int currentUserId = 17;
            var request = new DTO_CancelAppointmentRequest
            {
                AppointmentId = "APTFE52E87",
                Content = "Xóa APT123456"
            };

            var mockAppointmentInfo = new DTO_AppointmentInfo
            {
                AppointmentId = "APTFE52E87",
                PatientId = "BN-24",
                StatusId = "S-01", 
                TimeSlotId = "TS8100003"
            };

            _mockRepo
                .Setup(repo => repo.GetAppointmentInfo(request.AppointmentId))
                .ReturnsAsync(mockAppointmentInfo);

            _mockRepo
                .Setup(repo => repo.CancelAppointment(
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<int>()))
                .Returns(Task.CompletedTask);

            await _cancelService.CancelAppointment(request, currentUserId);

            _mockRepo.Verify(repo => repo.CancelAppointment(
                It.Is<string>(id => id == request.AppointmentId),
                It.Is<string>(tsId => tsId == mockAppointmentInfo.TimeSlotId),
                It.Is<int>(uid => uid == currentUserId)), Times.Once);
        }
    }
}
