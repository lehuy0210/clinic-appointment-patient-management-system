using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class BLL_WorkSchedule
    {
        DAL_WorkSchedule dalSystem = new DAL_WorkSchedule();

        public bool registerSpecialty(int userId, string specialtyId, out string message)
        {
            message = "";
            bool result = dalSystem.registerSpecialty(userId, specialtyId);

            if(result)
            {
                message = "Lưu thông tin chuyên khoa thành công";
                return true;
            }
            return false;
        }
    }
}
