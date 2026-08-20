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

        [Fact]
        public async Task test_dang_ky_lich_lam_viec_thanh_cong()
        {
            int? userId = 15;
            var request = new DTO_WorkScheduleRequest
            {
                DoctorId = "BS-01",
                Date = new DateOnly(2026, 8, 20),
                DayOff = "",
                StartTime = new TimeOnly(8, 0, 0),
                EndTime = new TimeOnly(11, 0, 0),
                MaxSlots = 20
            };

            _mockWorkScheduleRepository
                .Setup(repo => repo.RegisterSchedule(
                    userId,
                    request.DoctorId,
                    request.Date.Value,  
                    It.IsAny<string>(),
                    request.StartTime.Value,  
                    request.EndTime.Value, 
                    request.MaxSlots.Value))
                .Returns(Task.CompletedTask);

            await _workScheduleService.RegisterSchedule(userId, request);

            _mockWorkScheduleRepository.Verify(repo => repo.RegisterSchedule(
                    userId,
                    request.DoctorId,
                    request.Date.Value,   
                    It.IsAny<string>(),
                    request.StartTime.Value,
                    request.EndTime.Value, 
                    request.MaxSlots.Value), Times.Once);
        }

    }
}

