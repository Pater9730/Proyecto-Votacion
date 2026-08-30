using Microsoft.AspNetCore.Identity;
using P2.Models;
using P2.Models.Dtos;
using P2.Services.Interfaces;
using P2.Services.Interfaces.P2.Utilities.Jwt;
using P2.Utilities.Exceptions;


namespace P2.Services
{
    public class LoginService : ILoginService
    {
        private readonly UserManager<Usuario> _userManager;
        private readonly ITokenService _tokenService;

        public LoginService(UserManager<Usuario> userManager, ITokenService tokenService)
        {
            _userManager = userManager;
            _tokenService = tokenService;
        }

        public async Task<AuthDto> Register(RegisterDto dto)
        {
            var existente = await _userManager.FindByEmailAsync(dto.Email);
            if (existente is not null)
            {
                throw new VotesException("Ya existe un usuario registrado con ese correo");
            }

            var usuario = new Usuario
            {
                UserName = dto.Email,
                Email = dto.Email,
                fullname = dto.FullName
            };

            var resultado = await _userManager.CreateAsync(usuario, dto.Password);
            if (!resultado.Succeeded)
            {
                var errores = string.Join("; ", resultado.Errors.Select(e => e.Description));
                throw new VotesException(errores);
            }

            var (token, expiresAt) = _tokenService.GenerateToken(usuario);
            return new AuthDto
            {
                Token = token,
                ExpiresAt = expiresAt,
                Email = usuario.Email!,
                FullName = usuario.fullname
            };
        }

        public async Task<AuthDto> Login(LoginDto dto)
        {
            var usuario = await _userManager.FindByEmailAsync(dto.Email);
            if (usuario is null || !await _userManager.CheckPasswordAsync(usuario, dto.Password))
            {
                // Mismo mensaje para "no existe" y "clave incorrecta": evita que alguien
                // use el endpoint para averiguar qué correos están registrados.
                throw new VotesException("Correo o contraseña incorrectos");
            }

            var (token, expiresAt) = _tokenService.GenerateToken(usuario);
            return new AuthDto
            {
                Token = token,
                ExpiresAt = expiresAt,
                Email = usuario.Email!,
                FullName = usuario.fullname
            };
        }
    }
}
