using Dtos;
using Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class AuthenticationService
    {
        private readonly AuthenticationRepository _authRepository;

        public AuthenticationService(AuthenticationRepository authRepository)
        {
            _authRepository = authRepository;
        }
        public void Register(DTO_RegisterRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Username))
            {
                throw new ArgumentException("Tên đăng nhập không được để trống");
            }
            if (string.IsNullOrWhiteSpace(request.Password))
            {
                throw new ArgumentException("Mật khẩu không được để trống");
            }

            _authRepository.Register(request);
        }

    }
}
