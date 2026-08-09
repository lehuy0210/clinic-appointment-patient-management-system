using Dtos;
using Moq;
using Repositories;
using Services;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using Xunit;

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

        [Fact]
        public async Task test_luu_thong_tin_ca_nhan_thanh_cong()
        {
            int Id = 3;
            var request = new DTO_SavePatientInfoRequest
            {
                FullName = "Nguyen Van B",
                PhoneNumber = "1241241255",
                MedicalHistory = "Khong co",
                Gender = "Nam",
                Address = "TP HCM",
                DateOfBirth = new DateOnly(1990, 1, 1),
                Allergies = "Khong",
                Email = "nvb@gmail.com"
            };

            await _patientRecordService.SavePatientInfo(Id, request);

            _mockPatientRecordRepository.Verify(repo => repo.SavePatientInfo(Id, request), Times.Once);
        }

        [Fact]
        public async Task test_luong_thay_the_luu_thong_tin()
        {
            int currentUserId = 3;
            var saveRequest = new DTO_SavePatientInfoRequest
            {
                FullName = "Nguyen Van B",
                PhoneNumber = "1241241255",
                MedicalHistory = "Khong co",
                Gender = "Nam",
                Address = "TP HCM",
                DateOfBirth = new DateOnly(1990, 1, 1),
                Allergies = "Khong",
                Email = "nvb@gmail.com"
            };

            var createRequest = new DTO_CreatePatientRecordRequest
            {
                Id = currentUserId,
                IsActive = true
            };

            int expectedNewRecordId = currentUserId;

            _mockPatientRecordRepository.Setup(repo => repo.SavePatientInfo(It.IsAny<int>(), It.IsAny<DTO_SavePatientInfoRequest>()))
                        .Returns(Task.CompletedTask);

            _mockPatientRecordRepository.Setup(repo => repo.CreatePatientRecord(createRequest.Id, createRequest.IsActive))
                    .ReturnsAsync(expectedNewRecordId);

            await _patientRecordService.SavePatientInfo(currentUserId, saveRequest);
            var actualRecordId = await _patientRecordService.CreatePatientRecord(createRequest);

            _mockPatientRecordRepository.Verify(repo => repo.SavePatientInfo(currentUserId, saveRequest), Times.Once);
            _mockPatientRecordRepository.Verify(repo => repo.CreatePatientRecord(createRequest.Id, createRequest.IsActive), Times.Once);
        }

        [Fact]
        public async Task test_luu_thong_tin_sai_id_tai_khoan()
        {
            int Id = 16;
            var request = new DTO_SavePatientInfoRequest
            {
                FullName = "Nguyễn Văn A",
                PhoneNumber = "12312451251",
                MedicalHistory = "Không có",
                Gender = "Nam",
                Address = "123 Đường ABC",
                DateOfBirth = new DateOnly(1990, 05, 20),
                Allergies = "Khong",
                Email = "test"
            };

            string expectedErrorMessage = "Tài khoản không tồn tại";

            _mockPatientRecordRepository
                .Setup(repo => repo.SavePatientInfo(Id, request))
                .ThrowsAsync(new Exception(expectedErrorMessage));

            var exception = await Assert.ThrowsAsync<Exception>(() => _patientRecordService.SavePatientInfo(Id, request));

            Assert.Equal(expectedErrorMessage, exception.Message);
            _mockPatientRecordRepository.Verify(repo => repo.SavePatientInfo(Id, request), Times.Once);
        }

        [Fact]
        public void test_luu_thong_tin_sai_dinh_dang()
        {
            var request = new DTO_SavePatientInfoRequest
            {
                FullName = "Nguyễn Văn A",
                PhoneNumber = "12312451251",
                MedicalHistory = "Không có",
                Gender = "Nam",
                Address = "123 Đường ABC",
                DateOfBirth = new DateOnly(1990, 05, 20),
                Allergies = "Khong",
                Email = "test"
            };

            var validationContext = new ValidationContext(request);
            var validationResults = new List<ValidationResult>();

            bool isValid = Validator.TryValidateObject(request, validationContext, validationResults, true);

            Assert.False(isValid);
            Assert.Contains(validationResults, v => v.ErrorMessage == "Email không đúng định dạng.");
        }
    }
}
