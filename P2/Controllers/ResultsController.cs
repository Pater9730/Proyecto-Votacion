using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using P2.Services.Interfaces;

namespace P2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ResultsController : ControllerBase
    {
        private readonly IResultsService _resultsService;

        public ResultsController(IResultsService resultsService)
        {
            _resultsService = resultsService;
        }

        [HttpGet("Ganador")]
        public async Task<IActionResult> GetWinner()
        {
            return Ok(await _resultsService.GetWinner());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            return Ok(await _resultsService.GetByCandidateId(id));
        }
    }
}
