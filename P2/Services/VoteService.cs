using P1.Utilities.Exceptions;
using P2.Models.Dtos;
using P2.Repository.Interfaces;
using P2.Services.Interfaces;
using P2.Utilities.Mappings;

namespace P2.Services
{
    public class VoteService : IVotoService
    {
        private readonly IVoteRepository _voteRepository;
        private readonly ICandidateRepository _candidateRepository;

        public VoteService(IVoteRepository voteRepository, ICandidateRepository candidateRepository)
        {
            _voteRepository = voteRepository;
            _candidateRepository = candidateRepository;
        }

        public async Task<VoteDto> CreateVote(CreateVoteDto dto)
        {
            var candidate = await _candidateRepository.GetCandidateId(dto.CandidateId);
            if (candidate is null)
            {
                throw new VotesException("El candidato no existe");
            }

            var vote = dto.ToEntity();
            var created = await _voteRepository.CreateVote(vote);

            return created.ToDto();
        }
    }
}
