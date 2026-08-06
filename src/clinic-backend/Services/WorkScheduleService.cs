using Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class WorkScheduleService
    {
        private readonly WorkScheduleRepository _workScheduleRepository;

        public WorkScheduleService(WorkScheduleRepository workScheduleRepository)
        {
            _workScheduleRepository = workScheduleRepository;
        }

        public void RegisterSpecialty(int userId, string specialtyId)
        {
            _workScheduleRepository.RegisterSpecialty(userId, specialtyId);
        }
    }
}
