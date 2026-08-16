using Dtos; 
using Dtos.Prescriptions;
using Microsoft.Extensions.Configuration;
using Moq;
using Repositories; 
using Repositories.Prescriptions;
using Services; 
using Services.Prescriptions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace ApiTest
{
    public class TestCaseCreatePrescription
    {
        private readonly Mock<CreatePrescriptionRepository> _mockRepo;
        private readonly CreatePrescriptionService _service;

        public TestCaseCreatePrescription()
        {
            var mockSection = new Mock<IConfigurationSection>();
            mockSection.Setup(s => s["DefaultConnection"]).Returns("Server=fake;Database=fake;");

            var mockConfig = new Mock<IConfiguration>();
            mockConfig.Setup(c => c.GetSection("ConnectionStrings")).Returns(mockSection.Object);

            _mockRepo = new Mock<CreatePrescriptionRepository>(MockBehavior.Loose, mockConfig.Object);
            _service = new CreatePrescriptionService(_mockRepo.Object);
        }

        [Fact]
        public async Task test_ke_don_thuoc_thanh_cong()
        {
            int currentUserId = 15;
            var request = new DTO_CreatePrescriptionRequest
            {
                FormId = "EXMEF6D964",
                Medicines = new List<DTO_PrescriptionDetailRequest>
                {
                    new DTO_PrescriptionDetailRequest
                    {
                        MedicineId = "MED021",
                        Dosage = "Uống 1 gói/1 buổi sau ăn",
                        PrescribedQuantity = 6
                    },
                }
            };

            _mockRepo
                .Setup(repo => repo.CreatePrescription(
                    request.FormId,
                    currentUserId,
                    request.Medicines))
                .Returns(Task.CompletedTask);

            await _service.CreatePrescription(request, currentUserId);

            _mockRepo.Verify(repo => repo.CreatePrescription(
                request.FormId,
                currentUserId,
                request.Medicines), Times.Once);
        }
    }
}
