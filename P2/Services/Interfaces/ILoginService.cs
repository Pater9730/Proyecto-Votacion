using P2.Models.Dtos;

namespace P2.Services.Interfaces
{
    public interface ILoginService
    {
        Task<AuthDto> Register(RegisterDto dto);
        Task<AuthDto> Login(LoginDto dto);
    }
}
