using Dtos;
using Microsoft.Extensions.Configuration;
using Moq;
using Repositories;
using Services;
using System;
using Xunit;

namespace ApiTest
{
    public class TestCaseRegister
    {
        private readonly Mock<AuthenticationRepository> _mockAuthRepository;
        private readonly Mock<IConfiguration> _mockConfiguration;
        private readonly AuthenticationService _authService;

        public TestCaseRegister()
        {
            _mockAuthRepository = new Mock<AuthenticationRepository>();
            _mockConfiguration = new Mock<IConfiguration>();

            _authService = new AuthenticationService(_mockAuthRepository.Object, _mockConfiguration.Object);
        }

        [Fact]
        public void test_dang_ky_thanh_cong()
        {
            var request = new DTO_RegisterRequest
            {
                Username = "nguyenvanp",
                Password = "123456"
            };

            _authService.Register(request);

            _mockAuthRepository.Verify(repo => repo.Register(It.IsAny<DTO_RegisterRequest>()), Times.Once);
        }

        [Fact]
        public void test_dang_ky_username_rong()
        {
            var request = new DTO_RegisterRequest
            {
                Username = "",
                Password = "123456"
            };

            Assert.Throws<ArgumentException>(() => _authService.Register(request));

            Assert.Throws<ArgumentException>(() => _authService.Register(request));
            _mockAuthRepository.Verify(repo => repo.Register(It.IsAny<DTO_RegisterRequest>()), Times.Never);
        }

        [Fact]
        public void test_dang_ky_password_rong()
        {
            var request = new DTO_RegisterRequest
            {
                Username = "nguyenvanp",
                Password = ""
            };

            Assert.Throws<ArgumentException>(() => _authService.Register(request));

            Assert.Throws<ArgumentException>(() => _authService.Register(request));
            _mockAuthRepository.Verify(repo => repo.Register(It.IsAny<DTO_RegisterRequest>()), Times.Never);
        }

        [Fact]
        public void test_dang_ky_trung_ten_tai_khoan()
        {
            var request = new DTO_RegisterRequest
            {
                Username = "nguyenvanp",
                Password = "123456"
            };

            _mockAuthRepository
                .Setup(repo => repo.Register(It.IsAny<DTO_RegisterRequest>()))
                .Throws(new ArgumentException("Tên tài khoản đã tồn tại"));

            Assert.Throws<ArgumentException>(() => _authService.Register(request));
        }
    }
}
