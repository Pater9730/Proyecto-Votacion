using P2.Utilities.Exceptions;
using P2.Models.Dtos;
using P2.Repository.Interfaces;
using P2.Services.Interfaces;
using P2.Utilities.Mappings;

namespace P2.Services
{
    public class CandidateService : ICandidateService
    {
        private readonly ICandidateRepository _candidateRepository;

        public CandidateService(ICandidateRepository candidateRepository)
        {
            _candidateRepository = candidateRepository;
        }

        public async Task<IEnumerable<CandidateDto>> GetAll()
        {
            var candidates = await _candidateRepository.GetAll();
            return candidates.Select(c => c.ToDto());
        }

        public async Task<CandidateDto> GetCandidateById(int id)
        {
            var candidate = await _candidateRepository.GetCandidateId(id);

            if (candidate == null)
            {
                throw new VotesException("Candidate not found");
            }
            return candidate.ToDto();
        }

        public async Task<CandidateDto> CreateCandidate(CreateCandidateDto dto)
        {
            
            if (await _candidateRepository.ExistsCandidate(dto.DocumentNumber))
            {
                throw new VotesException("Candidate with the same document number already exists");
            }

            var candidate = dto.ToEntity();
            var created = await _candidateRepository.CreateCandidate(candidate);

            return created.ToDto();
        }

        public async Task<CandidateDto> UpdateCandidate(int id, UpdateCandidateDto dto)
        {
            var existingCandidate = await _candidateRepository.GetCandidateId(id);

            if (existingCandidate == null)
            {
                throw new VotesException("Candidate not found");
            }

            dto.ApplyTo(existingCandidate);

            var updated = await _candidateRepository.UpdateCandidate(existingCandidate);

            return updated.ToDto();
        }

        public async Task DeleteCandidate(int id)
        {
            var existingCandidate = await _candidateRepository.GetCandidateId(id);
            if (existingCandidate == null)
            {
                throw new VotesException("Candidate not found");
            }
            await _candidateRepository.DeleteCandidate(existingCandidate);
        }
    }
}
