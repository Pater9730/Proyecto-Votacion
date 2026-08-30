using P2.Models;
namespace P2.Services.Interfaces
    
{

    namespace P2.Utilities.Jwt
    {
        public interface ITokenService
        {
            (string Token, DateTime ExpiresAt) GenerateToken(Usuario usuario);
        }
    }
}