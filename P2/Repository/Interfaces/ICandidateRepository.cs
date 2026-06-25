using P2.Models;

namespace P2.Repository.Interfaces
{
    public interface ICandidateRepository
    {
        Task <IEnumerable<Candidate>> GetAll ();
        Task<Candidate?> GetCandidateId (int id);
        Task<Candidate> CreateCandidate (Candidate candidato);
        Task<Candidate> UpdateCandidate (Candidate candidato);
        Task DeleteCandidate (Candidate candidato);
        Task <bool> ExistsCandidate (string documentnumber);
    }
}
