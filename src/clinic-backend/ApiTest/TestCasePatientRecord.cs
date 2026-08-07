using Dtos;
using Moq;
using Repositories;
using Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiTest
{
    public class TestCasePatientRecord
    {
        private readonly Mock<PatientRecordRepository> _mockPatientRecordRepository;
        private readonly PatientRecordService _patientRecordService;

        public TestCasePatientRecord()
        {
            _mockPatientRecordRepository = new Mock<PatientRecordRepository>();
            _patientRecordService = new PatientRecordService(_mockPatientRecordRepository.Object);
        }

        private static PatientRecordService GetUnitUnderTest(out Mock<PatientRecordRepository> mockRepo)
        {
            mockRepo = new Mock<PatientRecordRepository>();
            PatientRecordService service = new PatientRecordService(mockRepo.Object);
            return service;
        }

        [Fact]
        public async Task test_luu_thong_tin_ca_nhan_thanh_cong()
        {
            var patientRecordService = GetUnitUnderTest(out var mockPatientRecordRepository);

            var request = new DTO_SavePatientInfoRequest
            {
                Id = 3,
                FullName = "Nguyen Van B",
                PhoneNumber = "1241241255",
                MedicalHistory = "Khong co",
                Gender = "Nam",
                Address = "TP HCM",
                DateOfBirth = new DateOnly(1990, 1, 1),
                Allergies = "Khong",
                Email = "nvb@gmail.com"
            };

            await patientRecordService.SavePatientInfo(request);

            mockPatientRecordRepository.Verify(repo => repo.SavePatientInfo(request), Times.Once);
        }
    }
}
