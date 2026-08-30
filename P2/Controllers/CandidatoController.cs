using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using P2.Models.Dtos;
using P2.Services.Interfaces;

namespace P2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CandidatoController : ControllerBase
    {
        private readonly ICandidateService _candidateService;

        public CandidatoController(ICandidateService candidateService)
        {
            _candidateService = candidateService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _candidateService.GetAll());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            return Ok(await _candidateService.GetCandidateById(id));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCandidateDto dto)
        {
            var candidato = await _candidateService.CreateCandidate(dto);
            return Ok(candidato);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateCandidateDto dto)
        {
            var candidato = await _candidateService.UpdateCandidate(id, dto);
            return Ok(candidato);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _candidateService.DeleteCandidate(id);
            return NoContent();
        }
    }
}
