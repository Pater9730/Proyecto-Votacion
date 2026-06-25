using P2.Models.Dtos;

namespace P2.Services.Interfaces
{
    public interface ICandidateService
    {
        Task<IEnumerable<CandidateDto>> GetAll();
        Task <CandidateDto> GetCandidateById (int id);
        Task<CandidateDto> CreateCandidate (CreateCandidateDto dto);
        Task<CandidateDto> UpdateCandidate (int id, UpdateCandidateDto dto);
        Task DeleteCandidate (int id);
    }
}
