using Microsoft.EntityFrameworkCore;
using P2.Models;
using P2.Repository.Interfaces;

namespace P2.Repository
{
    public class CandidateRepository : ICandidateRepository
    {
        private readonly AppDbContext _context;

        public CandidateRepository (AppDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Candidate>> GetAll ()
        {
            return await _context.Candidatos.ToListAsync();
        }
        public async Task<Candidate?> GetCandidateId (int id)
        {
            return await _context.Candidatos.FindAsync(id);
        }
        public async Task<Candidate> CreateCandidate (Candidate candidato)
        {
            _context.Candidatos.Add(candidato);
            await _context.SaveChangesAsync();
            return candidato;
        }
        public async Task<Candidate> UpdateCandidate (Candidate candidato)
        {
            _context.Candidatos.Update(candidato);
            await _context.SaveChangesAsync();
            return candidato;
        }
        public async Task DeleteCandidate (Candidate candidato)
        {
            _context.Candidatos.Remove(candidato);
            await _context.SaveChangesAsync();
        }
        public async Task <bool> ExistsCandidate (string documentnumber)
        {
            return await _context.Candidatos.AnyAsync(c => c.DocumentNumber == documentnumber);
        }




    }
}
    
    
