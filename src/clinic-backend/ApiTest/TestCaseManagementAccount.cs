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
    public class TestCaseManagementAccount
    {
        private readonly Mock<AuthenticationRepository> _mockAuthRepository;
        private readonly AuthenticationService _authService;

        public TestCaseManagementAccount()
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
        public void test_doi_mat_khau_thanh_cong()
        {
            var authService = GetUnitUnderTest(out var mockAuthRepository);

            int userId = 15;
            var request = new DTO_UpdatePasswordRequest
            {
                NewPassword = "789123"
            };

            string username = "doctora";

            mockAuthRepository.Setup(repo => repo.UpdatePassword(It.IsAny<int>(), It.IsAny<string>(), out username));

            authService.UpdatePassword(userId, request, out string actualUsername);

            Assert.Equal("doctora", actualUsername);

            mockAuthRepository.Verify(repo => repo.UpdatePassword(It.IsAny<int>(), It.IsAny<string>(), out username), Times.Once);
        }

        [Fact]
        public void test_doi_mat_khau_thieu_thong_tin_mat_khau()
        {
            var authService = GetUnitUnderTest(out var mockAuthRepository);

            int userId = 15;
            var request = new DTO_UpdatePasswordRequest
            {
                NewPassword = ""
            };

            string username = "doctora";

            var exception = Assert.Throws<ArgumentException>(() => authService.UpdatePassword(userId, request, out string username));

            authService.UpdatePassword(userId, request, out string actualUsername);

            Assert.Equal("Mật khẩu mới không được để trống", exception.Message);

            string anyString = It.IsAny<string>();
            mockAuthRepository.Verify(repo => repo.UpdatePassword(It.IsAny<int>(), It.IsAny<string>(), out username), Times.Once);
        }
        [Fact]
        public void test_xoa_tai_khoan_thanh_cong()
        {
            var authService = GetUnitUnderTest(out var mockAuthRepository);

            int Id = 8;
            bool isActive = false;

            authService.DeleteAccount(Id, isActive);

            mockAuthRepository.Verify(repo => repo.DeleteAccount(Id, isActive), Times.Once);
        }

        [Fact]
        public void test_xoa_tai_khoan_khong_tim_thay_tai_khoan()
        {
            var authService = GetUnitUnderTest(out var mockAuthRepository);

            int Id = 16;
            bool isActive = false;

            authService.DeleteAccount(Id, isActive);

            mockAuthRepository.Verify(repo => repo.DeleteAccount(Id, isActive), Times.Once);
        }

    }
}
