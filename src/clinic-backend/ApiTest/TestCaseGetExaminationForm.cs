using Api.Controllers;
using API.Controllers;
using Dtos;
using Dtos.Examinations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Moq;
using Repositories.Examinations;
using Services.Examinations;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Xunit;

namespace ApiTest
{
    public class TestCaseGetExaminationFormDetail
    {
        private readonly ExaminationController _controller;
        private readonly Mock<GetExaminationFormService> _mockService;

        public TestCaseGetExaminationFormDetail()
        {
            var inMemorySettings = new Dictionary<string, string> {
                {"ConnectionStrings:DefaultConnection", "Server=dummy;Database=dummy;Trusted_Connection=True;"}
            };
            var configuration = new ConfigurationBuilder().AddInMemoryCollection(inMemorySettings!).Build();
            var dummyRepo = new GetExaminationFormRepository(configuration);

            _mockService = new Mock<GetExaminationFormService>(dummyRepo);

            _mockService.Setup(s => s.GetExaminationForm("EXMFA68F4F", 10, "VT-04"))
                        .ReturnsAsync(new DTO_ExaminationFormResponse
                        {
                            FormId = "EXMFA68F4F",
                            FullName = "string",
                            DoctorName = "Bac Si A",
                            Diagnosis = "test",
                            LabTestRequest = "test",
                            LabTestResult = "test",
                            Medicines = new List<DTO_PrescriptionDetailResponse>()
                        });

            _controller = new ExaminationController(null!, _mockService.Object);
        }

        private void SetUserContext(string userId, string roleId)
        {
            var claims = new List<Claim>
            {
                new Claim("id", userId),
                new Claim(ClaimTypes.Role, roleId)
            };
            var identity = new ClaimsIdentity(claims, "TestAuth");
            var claimsPrincipal = new ClaimsPrincipal(identity);

            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = claimsPrincipal }
            };
        }

        [Fact]
        public async Task lay_thong_tin_phieu_kham_chi_tiet_thanh_cong()
        {
            SetUserContext("10", "VT-04");
            string targetFormId = "EXMFA68F4F";

            var result = await _controller.GetExaminationForm(targetFormId);

            var okResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(200, okResult.StatusCode);
            Assert.NotNull(okResult.Value);
        }
    }
}
