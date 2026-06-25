using P1.Utilities.Exceptions;
using P2.Models;
using P2.Models.Dtos;
using P2.Repository;
using P2.Repository.Interfaces;
using P2.Services.Interfaces;

namespace P2.Services
{
    public class CandidateService : ICandidateService
    {
        private readonly ICandidateRepository _candidateRepository;

        public CandidateService (ICandidateRepository candidateRepository)
        {
            _candidateRepository = candidateRepository;
        }
        public async Task<IEnumerable<CandidateDto>> GetAll()
        {
            var candidates = await _candidateRepository.GetAll();
            return candidates.Select(c => new CandidateDto
            {
                Name = c.Name,
                LastName = c.LastName,
                Politicalparty = c.Politicalparty

            });
        }
        public async Task<CandidateDto> GetCandidateById(int id)
        {
            var candidate = await _candidateRepository.GetCandidateId(id);

            if (candidate == null)
            {
                throw new VotesException("Candidate not found");
            }
            return new CandidateDto
            {
                Name = candidate.Name,
                LastName = candidate.LastName,
                Politicalparty = candidate.Politicalparty
            };
        }
        public async Task<CandidateDto> CreateCandidate(CreateCandidateDto dto)
        {
            if (dto.Age < 18)
            {
                throw new VotesException("Candidate must be at least 18 years old");
            }

            if (await _candidateRepository.ExistsCandidate(dto.DocumentNumber))
            {
                throw new VotesException("Candidate with the same document number already exists");
            }

            var candidate = new Candidate
            {
                Name = dto.Name,
                LastName = dto.LastName,
                Age = dto.Age,
                Politicalparty = dto.Politicalparty,
                DocumentNumber = dto.DocumentNumber
            };
            var create = await _candidateRepository.CreateCandidate(candidate);

            return new CandidateDto
            {
                Name = create.Name,
                LastName = create.LastName,
                Politicalparty = create.Politicalparty
            };
            
        }
        public async Task <CandidateDto> UpdateCandidate(int id, UpdateCandidateDto dto)
        {
            var existscandidate = await _candidateRepository.GetCandidateId(id);

            if (existscandidate == null)
            {
                throw new VotesException("Candidate not found");
            }
            if (dto.Age < 18)
            {
                throw new VotesException("Candidate must be at least 18 years old");
            }
            existscandidate.Name = dto.Name;
            existscandidate.LastName = dto.LastName;
            existscandidate.Age = dto.Age;
            existscandidate.Politicalparty = dto.Politicalparty;
            existscandidate.DocumentNumber = dto.DocumentNumber;

            var update = await _candidateRepository.UpdateCandidate(existscandidate);

            return new CandidateDto
            {
                Name = update.Name,
                LastName = update.LastName,
                Politicalparty = update.Politicalparty
            };

        }
        public async Task DeleteCandidate(int id)
        {
            var existscandidate = await _candidateRepository.GetCandidateId(id);
            if (existscandidate == null)
            {
                throw new VotesException("Candidate not found");
            }
            await _candidateRepository.DeleteCandidate(existscandidate);
        }


    }
}
