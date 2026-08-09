using Dtos;
using Microsoft.Extensions.Configuration;
using Moq;
using Repositories;
using Services;
using System;
using Xunit;

namespace ApiTest
{
    public class TestCaseLogin
    {
        private readonly Mock<AuthenticationRepository> _mockAuthRepository;
        private readonly Mock<IConfiguration> _mockConfiguration;
        private readonly AuthenticationService _authService;

        public TestCaseLogin()
        {
            _mockAuthRepository = new Mock<AuthenticationRepository>();
            _mockConfiguration = new Mock<IConfiguration>();

            _authService = new AuthenticationService(_mockAuthRepository.Object, _mockConfiguration.Object);
        }

        [Fact]
        public void test_dang_nhap_thanh_cong()
        {
            var request = new DTO_LoginRequest
            {
                Username = "doctora",
                Password = "123456"
            };

            string hashedPassword = BCrypt.Net.BCrypt.HashPassword("123456");

            var userInfo = new DTO_UserInfo
            {
                Username = "doctora",
                Password = hashedPassword
            };

            _mockAuthRepository
                .Setup(repo => repo.Login(It.IsAny<DTO_LoginRequest>()))
                .Returns(userInfo);

            var result = _authService.Login(request);

            Assert.NotNull(result);
            Assert.Equal("doctora", result.Username);

            _mockAuthRepository.Verify(repo => repo.Login(It.IsAny<DTO_LoginRequest>()), Times.Once);
        }

        [Fact]
        public void test_dang_nhap_that_bai()
        {
            var request = new DTO_LoginRequest
            {
                Username = "doctora",
                Password = "456789" 
            };

            string hashedPassword = BCrypt.Net.BCrypt.HashPassword("123456");

            var userInfo = new DTO_UserInfo
            {
                Username = "doctora",
                Password = hashedPassword
            };

            _mockAuthRepository
                .Setup(repo => repo.Login(It.IsAny<DTO_LoginRequest>()))
                .Returns(userInfo);

            Assert.Throws<ArgumentException>(() => _authService.Login(request));

            _mockAuthRepository.Verify(repo => repo.Login(It.IsAny<DTO_LoginRequest>()), Times.Once);
        }
    }
}
