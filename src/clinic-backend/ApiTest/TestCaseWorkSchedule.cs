using API.Controllers;
using Dtos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.Extensions.Configuration;
using Moq;
using Repositories;
using Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace ApiTest
{
    public class TestCaseWorkSchedule
    {
        private readonly Mock<WorkScheduleRepository> _mockWorkScheduleRepository;
        private readonly WorkScheduleService _workScheduleService;

        public TestCaseWorkSchedule()
        {
            _mockWorkScheduleRepository = new Mock<WorkScheduleRepository>();
            _workScheduleService = new WorkScheduleService(_mockWorkScheduleRepository.Object);
        }

        [Fact]
        public void test_dang_ky_chuyen_khoa_thanh_cong()
        {
            int Id = 15;
            var request = new DTO_RegisterSpecialtyRequest
            {
                SpecialtyId = "CK-01"
            };

            _mockWorkScheduleRepository
                   .Setup(repo => repo.RegisterSpecialty(Id, request.SpecialtyId));

            _workScheduleService.RegisterSpecialty(Id, request.SpecialtyId);

            _mockWorkScheduleRepository.Verify(repo => repo.RegisterSpecialty(Id, request.SpecialtyId), Times.Once);
        }

    }
}

