using Microsoft.EntityFrameworkCore;
using P2.Models;
using P2.Models.Dtos;
using P2.Repository.Interfaces;

namespace P2.Repository
{
    // Nota: esta consulta agrega datos de dos tablas (Candidatos + conteo de Votos),
    // por eso proyecta directo a ResultsDto en vez de devolver una entidad.
    public class ResultsRepository : IResultsRepository
    {
        private readonly AppDbContext _context;

        public ResultsRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ResultsDto?> GetWinner()
        {
            return await _context.Candidatos.Select(c => new ResultsDto
            {
                Id = c.Id,
                Nombre = c.Name,
                TotalVotos = _context.Votos.Count(v => v.CandidateId == c.Id)
            })
            .OrderByDescending(r => r.TotalVotos)
            .FirstOrDefaultAsync();
        }

        public async Task<ResultsDto?> GetByCandidateId(int id)
        {
            return await _context.Candidatos.Where(c => c.Id == id).Select(c => new ResultsDto
            {
                Id = c.Id,
                Nombre = c.Name,
                TotalVotos = _context.Votos.Count(v => v.CandidateId == c.Id)
            })
            .FirstOrDefaultAsync();
        }
    }
}
