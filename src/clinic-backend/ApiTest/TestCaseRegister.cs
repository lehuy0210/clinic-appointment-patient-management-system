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
    public class TestCaseRegister
    {
        private readonly Mock<AuthenticationRepository> _mockAuthRepository;
        private readonly AuthenticationService _authService;
        public TestCaseRegister()
        {
            _mockAuthRepository = new Mock<AuthenticationRepository>();
            _authService = new AuthenticationService(_mockAuthRepository.Object);
        }


        [Fact]
        public void test_dang_ky_thanh_cong()
        {
            var authService = GetUnitUnderTest(out var mockAuthRepository);

            var request = new DTO_RegisterRequest
            {
                Username = "nguyenvanp",
                Password = "123456"
            };

            _authService.Register(request);

            _mockAuthRepository.Verify(repo => repo.Register(It.IsAny<DTO_RegisterRequest>()), Times.Once);
        }

        private static AuthenticationService GetUnitUnderTest(out Mock<AuthenticationRepository> mockRepo)
        {
            mockRepo = new Mock<AuthenticationRepository>();

            AuthenticationService service = new AuthenticationService(mockRepo.Object);

            return service;
        }

        [Fact]
        public void test_dang_ky_username_rong()
        {
            var authService = GetUnitUnderTest(out var mockAuthRepository);

            var request = new DTO_RegisterRequest
            {
                Username = "",
                Password = "123456"
            };

            _authService.Register(request);

            mockAuthRepository.Verify(repo => repo.Register(It.IsAny<DTO_RegisterRequest>()), Times.Never);
        }

        [Fact]
        public void test_dang_ky_password_rong()
        {
            var authService = GetUnitUnderTest(out var mockAuthRepository);

            var request = new DTO_RegisterRequest
            {
                Username = "nguyenvanp",
                Password = ""
            };

            _authService.Register(request);

            mockAuthRepository.Verify(repo => repo.Register(It.IsAny<DTO_RegisterRequest>()), Times.Never);
        }

        [Fact]
        public void test_dang_ky_trung_ten_tai_khoan()
        {
            var authService = GetUnitUnderTest(out var mockAuthRepository);

            var request = new DTO_RegisterRequest
            {
                Username = "nguyenvanp",
                Password = "123456"
            };

            authService.Register(request);

            mockAuthRepository.Verify(repo => repo.Register(It.IsAny<DTO_RegisterRequest>()), Times.Never);
        }
    }
}
