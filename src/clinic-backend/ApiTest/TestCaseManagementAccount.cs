using Dtos;
using Microsoft.Extensions.Configuration;
using Moq;
using Repositories;
using Services;
using System;
using Xunit;

namespace ApiTest
{
    public class TestCaseManagementAccount
    {
        private readonly Mock<AuthenticationRepository> _mockAuthRepository;
        private readonly Mock<IConfiguration> _mockConfiguration;
        private readonly AuthenticationService _authService;

        public TestCaseManagementAccount()
        {
            _mockAuthRepository = new Mock<AuthenticationRepository>();
            _mockConfiguration = new Mock<IConfiguration>();

            _authService = new AuthenticationService(_mockAuthRepository.Object, _mockConfiguration.Object);
        }

        [Fact]
        public void test_doi_mat_khau_thanh_cong()
        {
            int userId = 15;
            var request = new DTO_UpdatePasswordRequest
            {
                NewPassword = "789123"
            };

            string username = "doctora";

            _mockAuthRepository.Setup(repo => repo.UpdatePassword(It.IsAny<int>(), It.IsAny<string>(), out username));

            _authService.UpdatePassword(userId, request, out string actualUsername);

            Assert.Equal("doctora", actualUsername);

            _mockAuthRepository.Verify(repo => repo.UpdatePassword(It.IsAny<int>(), It.IsAny<string>(), out username), Times.Once);
        }

        [Fact]
        public void test_doi_mat_khau_thieu_thong_tin_mat_khau()
        {
            int userId = 15;
            var request = new DTO_UpdatePasswordRequest
            {
                NewPassword = ""
            };

            string username = "doctora";

            var exception = Assert.Throws<ArgumentException>(() => _authService.UpdatePassword(userId, request, out username));

            Assert.Equal("Mật khẩu mới không được để trống", exception.Message);

            _mockAuthRepository.Verify(repo => repo.UpdatePassword(It.IsAny<int>(), It.IsAny<string>(), out username), Times.Never);
        }

        [Fact]
        public void test_xoa_tai_khoan_thanh_cong()
        {
            int Id = 8;
            bool isActive = false;

            _authService.DeleteAccount(Id, isActive);

            _mockAuthRepository.Verify(repo => repo.DeleteAccount(Id, isActive), Times.Once);
        }

        [Fact]
        public void test_xoa_tai_khoan_khong_tim_thay_tai_khoan()
        {
            int Id = 16;
            bool isActive = false;

            _mockAuthRepository
                .Setup(repo => repo.DeleteAccount(Id, isActive))
                .Throws(new Exception("Tài khoản không tồn tại"));

            var exception = Assert.Throws<Exception>(() => _authService.DeleteAccount(Id, isActive));

            Assert.Equal("Tài khoản không tồn tại", exception.Message);

            _mockAuthRepository.Verify(repo => repo.DeleteAccount(Id, isActive), Times.Once);
        }
    }
}
