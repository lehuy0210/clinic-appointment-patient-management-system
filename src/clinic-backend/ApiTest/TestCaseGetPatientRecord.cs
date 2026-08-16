using API.Controllers;
using Dtos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration; 
using Repositories;
using Services;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Xunit;

namespace ApiTest
{
    public class FakePatientRecordRepository : PatientRecordRepository
    {
        public FakePatientRecordRepository() : base(GetDummyConfiguration()) { }

        private static IConfiguration GetDummyConfiguration()
        {
            var inMemorySettings = new Dictionary<string, string> {
                {"ConnectionStrings:DefaultConnection", "Server=dummy;Database=dummy;Trusted_Connection=True;"}
            };

            return new ConfigurationBuilder()
                .AddInMemoryCollection(inMemorySettings!)
                .Build();
        }

        public override async Task<PatientRecordEntity> GetPatientRecordAsync(int userId)
        {
            return await Task.FromResult(new PatientRecordEntity
            {
                RecordId = "HSBN-10",
                CreatedDate = DateTime.Now,
                Id = 10,
                PatientId = "BN-10",
                FullName = "string",
                Email = "user@example.com",
                PhoneNumber = "string",
                MedicalHistory = "string",
                Allergies = "string",
                Gender = "strin",
                Address = "string",
                DateOfBirth = new DateOnly(2026, 8, 10)
            });
        }
    }

    public class TestCaseGetPatientRecord
    {
        private readonly PatientRecordController _controller;

        public TestCaseGetPatientRecord()
        {
            var fakeRepo = new FakePatientRecordRepository();
            var service = new PatientRecordService(fakeRepo);
            _controller = new PatientRecordController(service);
        }

        private void SetUserContext(string userId, string role)
        {
            var claims = new List<Claim>
            {
                new Claim("id", userId),
                new Claim(ClaimTypes.Role, role)
            };
            var identity = new ClaimsIdentity(claims, "TestAuth");
            var claimsPrincipal = new ClaimsPrincipal(identity);

            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = claimsPrincipal }
            };
        }

        [Fact]
        public async Task xem_thong_tin_thanh_cong()
        {
            SetUserContext("10", "VT-04");
            int? routeId = null;

            var result = await _controller.GetPatientRecord(routeId);

            var okResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(200, okResult.StatusCode);
            Assert.NotNull(okResult.Value);
        }
    }
}
