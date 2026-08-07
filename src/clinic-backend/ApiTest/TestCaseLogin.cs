using Dtos;
using Moq;
using Repositories;
using Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace ApiTest
{
    public class TestCaseLogin
    {
        private readonly Mock<AuthenticationRepository> _mockAuthRepository;
        private readonly AuthenticationService _authService;

        public TestCaseLogin()
        {
            _mockAuthRepository = new Mock<AuthenticationRepository>();
            _authService = new AuthenticationService(_mockAuthRepository.Object);
        }

        private static AuthenticationService GetUnitUnderTest(out Mock<AuthenticationRepository> mockRepo)
        {
            mockRepo = new Mock<AuthenticationRepository>();

            AuthenticationService service = new AuthenticationService(mockRepo.Object);

            return service;
        }

        [Fact]
        public void test_dang_nhap_thanh_cong()
        {
            var authService = GetUnitUnderTest(out var mockAuthRepository);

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
            var authService = GetUnitUnderTest(out var mockAuthRepository);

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

            var result = _authService.Login(request);

            Assert.NotNull(result);
            Assert.Equal("doctora", result.Username);

            _mockAuthRepository.Verify(repo => repo.Login(It.IsAny<DTO_LoginRequest>()), Times.Once);
        }
    }
}
