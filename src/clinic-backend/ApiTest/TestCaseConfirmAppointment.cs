using Dtos.Appointments;
using Microsoft.Extensions.Configuration;
using Moq;
using Repositories.Appointments;
using Services.Appointments;
using System.Threading.Tasks;
using Xunit;

namespace ApiTest
{
    public class TestCaseConfirmAppointment
    {
        private readonly Mock<ConfirmAppointmentRepository> _mockRepo;
        private readonly ConfirmAppointmentService _confirmService;

        public TestCaseConfirmAppointment()
        {
            var mockSection = new Mock<IConfigurationSection>();
            mockSection.Setup(s => s["DefaultConnection"]).Returns("Server=fake;Database=fake;");

            var mockConfig = new Mock<IConfiguration>();
            mockConfig.Setup(c => c.GetSection("ConnectionStrings")).Returns(mockSection.Object);

            _mockRepo = new Mock<ConfirmAppointmentRepository>(MockBehavior.Loose, mockConfig.Object);
            _confirmService = new ConfirmAppointmentService(_mockRepo.Object);
        }

        [Fact]
        public async Task test_xac_nhan_lich_hen_thanh_cong()
        {
            int currentUserId = 17;
            var request = new DTO_ConfirmAppointmentRequest
            {
                AppointmentId = "APT045B725",
                NewStatusId = "S-02"
            };

            _mockRepo
                .Setup(repo => repo.ConfirmAppointment(
                    request.AppointmentId,
                    request.NewStatusId,
                    currentUserId))
                .Returns(Task.CompletedTask);

            await _confirmService.ConfirmAppointment(request, currentUserId);

            _mockRepo.Verify(repo => repo.ConfirmAppointment(
                request.AppointmentId,
                request.NewStatusId,
                currentUserId), Times.Once);
        }

        [Fact]
        public async Task test_xac_nhan_lich_kham_thanh_cong()
        {
            int currentUserId = 15;

            var request = new DTO_ConfirmAppointmentRequest
            {
                AppointmentId = "APT045B725",
                NewStatusId = "S-03"
            };

            _mockRepo
                .Setup(repo => repo.ConfirmAppointment(
                    request.AppointmentId,
                    request.NewStatusId,
                    currentUserId))
                .Returns(Task.CompletedTask);

            await _confirmService.ConfirmAppointment(request, currentUserId);

            _mockRepo.Verify(repo => repo.ConfirmAppointment(
                request.AppointmentId,
                request.NewStatusId,
                currentUserId), Times.Once);
        }
    }
}
