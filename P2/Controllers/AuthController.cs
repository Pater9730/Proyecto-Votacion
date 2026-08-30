using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using P2.Models.Dtos;
using P2.Services.Interfaces;

namespace P2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    
    public class AuthController : ControllerBase
    {
        private readonly ILoginService _loginService;

        public AuthController(ILoginService loginService)
        {
            _loginService = loginService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            var resultado = await _loginService.Register(dto);
            return Ok(resultado);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var resultado = await _loginService.Login(dto);
            return Ok(resultado);
        }
    }
}
