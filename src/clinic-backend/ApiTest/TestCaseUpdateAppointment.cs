using Dtos.Appointments;
using Microsoft.Extensions.Configuration;
using Moq;
using Repositories.Appointments;
using Services.Appointments;
using System.Threading.Tasks;
using Xunit;

namespace ApiTest
{
    public class TestCaseUpdateAppointment
    {
        private readonly Mock<UpdateAppointmentRepository> _mockRepo;
        private readonly UpdateAppointmentService _updateService;

        public TestCaseUpdateAppointment()
        {
            var mockSection = new Mock<IConfigurationSection>();
            mockSection.Setup(s => s["DefaultConnection"]).Returns("Server=fake;Database=fake;");

            var mockConfig = new Mock<IConfiguration>();
            mockConfig.Setup(c => c.GetSection("ConnectionStrings")).Returns(mockSection.Object);

            _mockRepo = new Mock<UpdateAppointmentRepository>(MockBehavior.Loose, mockConfig.Object);

            _updateService = new UpdateAppointmentService(_mockRepo.Object);
        }

        [Fact]
        public async Task test_cap_nhat_lich_kham_thanh_cong()
        {
            int currentUserId = 17;
            var request = new DTO_UpdateAppointmentRequest
            {
                OldAppointmentId = "APT0BB2C26",
                PatientId = "BN-65",
                NewTimeSlotId = "TS8100003"
            };

            string expectedNewAppointmentId = "APT5FA04C5";

            _mockRepo
                .Setup(repo => repo.UpdateAppointment(
                    request.OldAppointmentId,
                    request.PatientId,
                    request.NewTimeSlotId,
                    currentUserId))
                .ReturnsAsync(expectedNewAppointmentId);

            var actualNewAppointmentId = await _updateService.UpdateAppointment(request, currentUserId);

            Assert.NotNull(actualNewAppointmentId);
            Assert.Equal(expectedNewAppointmentId, actualNewAppointmentId);

            _mockRepo.Verify(repo => repo.UpdateAppointment(
                request.OldAppointmentId,
                request.PatientId,
                request.NewTimeSlotId,
                currentUserId), Times.Once);
        }

        [Fact]
        public async Task test_cap_nhat_lich_kham_that_bai_vi_lich_da_bi_huy()
        {
            int currentUserId = 17;
            var request = new DTO_UpdateAppointmentRequest
            {
                OldAppointmentId = "APTFE52E87",
                PatientId = "BN-24",
                NewTimeSlotId = "BS-1TS2"
            };

            string expectedErrorMessage = "ALREADY_CANCELED: Lịch khám cũ đã bị hủy, không thể cập nhật.";

            _mockRepo
                .Setup(repo => repo.UpdateAppointment(
                    request.OldAppointmentId,
                    request.PatientId,
                    request.NewTimeSlotId,
                    currentUserId))
                .ThrowsAsync(new System.Exception(expectedErrorMessage));

            var exception = await Assert.ThrowsAsync<System.Exception>(() =>
                _updateService.UpdateAppointment(request, currentUserId));

            Assert.Contains("ALREADY_CANCELED", exception.Message);
            Assert.Contains("Lịch khám cũ đã bị hủy", exception.Message);

            _mockRepo.Verify(repo => repo.UpdateAppointment(
                request.OldAppointmentId,
                request.PatientId,
                request.NewTimeSlotId,
                currentUserId), Times.Once);
        }
    }
}
