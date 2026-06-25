using P2.Models.Dtos;

namespace P2.Services.Interfaces
{
    public interface ILoginService
    {
        Task Register(RegisterDto dto);
        Task Login(LoginDto dto);
    }
}
