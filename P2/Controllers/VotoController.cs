using Microsoft.AspNetCore.Mvc;
using P2.Models.Dtos;
using P2.Services.Interfaces;

namespace P2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VotoController : ControllerBase
    {
        private readonly IVotoService _votoService;

        public VotoController(IVotoService votoService)
        {
            _votoService = votoService;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateVoteDto dto)
        {
            var voto = await _votoService.CreateVote(dto);
            return Ok(voto);
        }
    }
}
