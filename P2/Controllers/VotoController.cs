using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using P2.Models.Dtos;
using P2.Services.Interfaces;
using System.Security.Claims;

namespace P2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class VotoController : ControllerBase
    {
        private readonly IVoteService _votoService;

        public VotoController(IVoteService votoService)
        {
            _votoService = votoService;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateVoteDto dto)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var voto = await _votoService.CreateVote(dto , userId);
            return Ok(voto);
        }
    }
}
