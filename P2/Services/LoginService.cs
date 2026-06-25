using P2.Models.Dtos;
using P2.Services.Interfaces;

namespace P2.Services
{
    public class LoginService : ILoginService
    {
        Task ILoginService.Login(LoginDto dto)
        {
            throw new NotImplementedException();
        }

        Task ILoginService.Register(RegisterDto dto)
        {
            throw new NotImplementedException();
        }
    }
}
