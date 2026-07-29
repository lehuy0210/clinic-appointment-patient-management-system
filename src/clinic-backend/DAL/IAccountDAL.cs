using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public interface IAccountDAL
    {
        bool insertAccount(DTO_User user);
        string GenerateNewId(string roleId, string prefix);
    }
}
