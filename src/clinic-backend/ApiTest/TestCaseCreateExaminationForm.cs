using Dtos; 
using Dtos.Examinations;
using Microsoft.Extensions.Configuration;
using Moq;
using Repositories; 
using Repositories.Examinations;
using Services; 
using Services.Examinations;
using System.Threading.Tasks;
using Xunit;

namespace ApiTest
{
    public class TestCaseCreateExaminationForm
    {
        private readonly Mock<CreateExaminationFormRepository> _mockRepo;
        private readonly CreateExaminationFormService _service;

        public TestCaseCreateExaminationForm()
        {
            var mockSection = new Mock<IConfigurationSection>();
            mockSection.Setup(s => s["DefaultConnection"]).Returns("Server=fake;Database=fake;");

            var mockConfig = new Mock<IConfiguration>();
            mockConfig.Setup(c => c.GetSection("ConnectionStrings")).Returns(mockSection.Object);

            _mockRepo = new Mock<CreateExaminationFormRepository>(MockBehavior.Loose, mockConfig.Object);
            _service = new CreateExaminationFormService(_mockRepo.Object);
        }

        [Fact]
        public async Task test_ghi_phieu_kham_thanh_cong()
        {
            int currentUserId = 15; 
            var request = new DTO_CreateExaminationFormRequest
            {
                AppointmentId = "APT045B725",
                Diagnosis = "Viêm họng cấp",
                LabTestRequest = "Xét nghiệm máu tổng quát",
                LabTestResult = "Bình thường"
            };

            string expectedFormId = "EXM5550DA8"; 

            _mockRepo
                .Setup(repo => repo.CreateExaminationForm(
                    request.AppointmentId,
                    request.Diagnosis,
                    request.LabTestRequest,
                    request.LabTestResult,
                    currentUserId))
                .ReturnsAsync(expectedFormId);

            var actualFormId = await _service.CreateExaminationForm(request, currentUserId);

            Assert.NotNull(actualFormId);
            Assert.Equal(expectedFormId, actualFormId);

            _mockRepo.Verify(repo => repo.CreateExaminationForm(
                request.AppointmentId,
                request.Diagnosis,
                request.LabTestRequest,
                request.LabTestResult,
                currentUserId), Times.Once);
        }
    }
}
